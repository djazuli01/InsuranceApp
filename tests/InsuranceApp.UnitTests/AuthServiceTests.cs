using InsuranceApp.Application.Auth.DTOs;
using InsuranceApp.Application.Auth.Services;
using InsuranceApp.Application.Common;
using InsuranceApp.Application.Common.Exceptions;
using InsuranceApp.Application.Common.Options;
using InsuranceApp.Infrastructure.Security;
using InsuranceApp.UnitTests.Fakes;
using Microsoft.Extensions.Options;

namespace InsuranceApp.UnitTests;

public class AuthServiceTests
{
    private const string TestSigningKey = "unit-test-signing-key-that-is-at-least-32-bytes-long!!";

    private readonly FakeDateTimeProvider _clock = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly InMemoryUserRepository _userRepository = new();
    private readonly InMemoryRefreshTokenRepository _refreshTokenRepository = new();
    private readonly JwtTokenService _tokenService;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var jwtOptions = Options.Create(new JwtOptions
        {
            Issuer = "InsuranceApp.Tests",
            Audience = "InsuranceApp.Tests.Client",
            SigningKey = TestSigningKey,
            AccessTokenMinutes = 15,
            RefreshTokenDays = 7
        });

        _tokenService = new JwtTokenService(jwtOptions, _clock);
        _sut = new AuthService(
            _userRepository,
            _refreshTokenRepository,
            _unitOfWork,
            _passwordHasher,
            _tokenService,
            _clock);
    }

    private async Task<(Guid UserId, LoginResponse Tokens)> RegisterAndLoginAsync(
        string username = "john.doe",
        string password = "Password123")
    {
        var reg = await _sut.RegisterAsync(new RegisterRequest(username, password));
        Assert.True(reg.IsSuccess);

        var login = await _sut.LoginAsync(new LoginRequest(username, password));
        Assert.True(login.IsSuccess);

        // Mirror EF Core navigation property load used by RefreshAsync.
        var user = _userRepository.Users.Single(u => u.Id == reg.Value!.Id);
        foreach (var token in _refreshTokenRepository.Tokens.Where(t => t.UserId == user.Id))
        {
            token.User = user;
        }

        return (reg.Value!.Id, login.Value!);
    }

    [Fact]
    public async Task Register_WithValidDetails_CreatesUserWithHashedPasswordAndNoTokens()
    {
        var result = await _sut.RegisterAsync(new RegisterRequest("alice_01", "SecurePass1"));

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value!.Id);
        Assert.Equal("alice_01", result.Value.Username);

        var storedUser = Assert.Single(_userRepository.Users);
        Assert.Equal("ALICE_01", storedUser.NormalizedUsername);
        Assert.NotEqual("SecurePass1", storedUser.PasswordHash);
        Assert.Empty(_refreshTokenRepository.Tokens);
    }

    [Fact]
    public async Task Register_WithDuplicateUsernameDifferentCase_ReturnsConflict()
    {
        await _sut.RegisterAsync(new RegisterRequest("John.Doe", "Password123"));

        var duplicate = await _sut.RegisterAsync(new RegisterRequest("john.doe", "AnotherPass1"));

        Assert.False(duplicate.IsSuccess);
        Assert.Equal(ErrorType.Conflict, duplicate.ErrorType);
        Assert.Single(_userRepository.Users);
    }

    [Fact]
    public async Task Register_WhenRaceConditionThrowsDuplicate_ReturnsConflict()
    {
        _unitOfWork.ExceptionToThrow = new DuplicateResourceException("Unique violation");

        var result = await _sut.RegisterAsync(new RegisterRequest("race.user", "Password123"));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Theory]
    [InlineData(null, "Password123", "username")]
    [InlineData("", "Password123", "username")]
    [InlineData("ab", "Password123", "username")]
    [InlineData("bad name!", "Password123", "username")]
    [InlineData("valid_user", null, "password")]
    [InlineData("valid_user", "short1", "password")]
    [InlineData("valid_user", "alllettersonly", "password")]
    [InlineData("valid_user", "1234567890", "password")]
    public async Task Register_WithInvalidInputs_ReturnsValidationError(
        string? username,
        string? password,
        string expectedField)
    {
        var result = await _sut.RegisterAsync(new RegisterRequest(username, password));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
        Assert.NotNull(result.ValidationErrors);
        Assert.Contains(expectedField, result.ValidationErrors.Keys);
        Assert.Empty(_userRepository.Users);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokensAndStoresRefreshTokenHash()
    {
        await _sut.RegisterAsync(new RegisterRequest("john.doe", "Password123"));

        var result = await _sut.LoginAsync(new LoginRequest("JOHN.DOE", "Password123"));

        Assert.True(result.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(result.Value!.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(result.Value.RefreshToken));
        Assert.Equal(_clock.UtcNow.AddMinutes(15), result.Value.ExpiresAt);

        var storedToken = Assert.Single(_refreshTokenRepository.Tokens);
        Assert.NotEqual(result.Value.RefreshToken, storedToken.TokenHash);
        Assert.Equal(_tokenService.HashRefreshToken(result.Value.RefreshToken), storedToken.TokenHash);
    }

    [Fact]
    public async Task Login_WithWrongPasswordOrUnknownUser_ReturnsIdenticalUnauthorizedMessage()
    {
        await _sut.RegisterAsync(new RegisterRequest("existing.user", "Password123"));

        var wrongPassword = await _sut.LoginAsync(new LoginRequest("existing.user", "WrongPass1"));
        var unknownUser = await _sut.LoginAsync(new LoginRequest("nobody", "Password123"));

        Assert.Equal(ErrorType.Unauthorized, wrongPassword.ErrorType);
        Assert.Equal(ErrorType.Unauthorized, unknownUser.ErrorType);
        Assert.Equal(wrongPassword.ErrorMessage, unknownUser.ErrorMessage);
        Assert.Equal(1, _passwordHasher.DummyVerifyCalls);
        Assert.Empty(_refreshTokenRepository.Tokens);
    }

    [Theory]
    [InlineData(null, "Password123", "username")]
    [InlineData("john.doe", "", "password")]
    public async Task Login_WithMissingCredentials_ReturnsValidationError(
        string? username,
        string? password,
        string expectedField)
    {
        var result = await _sut.LoginAsync(new LoginRequest(username, password));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
        Assert.Contains(expectedField, result.ValidationErrors!.Keys);
    }

    [Fact]
    public async Task Refresh_WithValidToken_RotatesAndRevokesOldToken()
    {
        var (userId, initial) = await RegisterAndLoginAsync();

        var refreshed = await _sut.RefreshAsync(userId, new RefreshTokenRequest(initial.RefreshToken));

        Assert.True(refreshed.IsSuccess);
        Assert.NotEqual(initial.RefreshToken, refreshed.Value!.RefreshToken);
        Assert.Equal(2, _refreshTokenRepository.Tokens.Count);

        var oldEntity = _refreshTokenRepository.Tokens.Single(
            t => t.TokenHash == _tokenService.HashRefreshToken(initial.RefreshToken));
        var newEntity = _refreshTokenRepository.Tokens.Single(
            t => t.TokenHash == _tokenService.HashRefreshToken(refreshed.Value.RefreshToken));

        Assert.True(oldEntity.IsRevoked);
        Assert.Equal(newEntity, oldEntity.ReplacedByToken);
        oldEntity.ReplacedByTokenId = newEntity.Id; // simulate EF Core FK fix-up
        Assert.False(newEntity.IsRevoked);
    }

    [Fact]
    public async Task Refresh_ReusingOldRotatedToken_ReturnsUnauthorizedAndRevokesAllUserTokens()
    {
        var (userId, initial) = await RegisterAndLoginAsync();
        var refreshed = await _sut.RefreshAsync(userId, new RefreshTokenRequest(initial.RefreshToken));
        Assert.True(refreshed.IsSuccess);

        // Simulate EF Core setting ReplacedByTokenId on save.
        var oldEntity = _refreshTokenRepository.Tokens.Single(
            t => t.TokenHash == _tokenService.HashRefreshToken(initial.RefreshToken));
        var newEntity = _refreshTokenRepository.Tokens.Single(
            t => t.TokenHash == _tokenService.HashRefreshToken(refreshed.Value!.RefreshToken));
        oldEntity.ReplacedByTokenId = newEntity.Id;

        var reuseResult = await _sut.RefreshAsync(userId, new RefreshTokenRequest(initial.RefreshToken));

        Assert.False(reuseResult.IsSuccess);
        Assert.Equal(ErrorType.Unauthorized, reuseResult.ErrorType);
        Assert.All(_refreshTokenRepository.Tokens.Where(t => t.UserId == userId), t => Assert.True(t.IsRevoked));
    }

    [Fact]
    public async Task Refresh_WithExpiredOrUnknownOrOtherUsersToken_ReturnsUnauthorized()
    {
        var (userId, initial) = await RegisterAndLoginAsync("user.one", "Password123");
        var (otherUserId, _) = await RegisterAndLoginAsync("user.two", "Password123");

        var unknownResult = await _sut.RefreshAsync(userId, new RefreshTokenRequest("unknown-token"));
        Assert.Equal(ErrorType.Unauthorized, unknownResult.ErrorType);

        var wrongOwnerResult = await _sut.RefreshAsync(otherUserId, new RefreshTokenRequest(initial.RefreshToken));
        Assert.Equal(ErrorType.Unauthorized, wrongOwnerResult.ErrorType);

        _clock.Advance(TimeSpan.FromDays(8));
        var expiredResult = await _sut.RefreshAsync(userId, new RefreshTokenRequest(initial.RefreshToken));
        Assert.Equal(ErrorType.Unauthorized, expiredResult.ErrorType);
    }

    [Fact]
    public async Task Logout_RevokesToken_IsIdempotent_AndBlocksSubsequentRefresh()
    {
        var (userId, tokens) = await RegisterAndLoginAsync();

        var firstLogout = await _sut.LogoutAsync(userId, new LogoutRequest(tokens.RefreshToken));
        var secondLogout = await _sut.LogoutAsync(userId, new LogoutRequest(tokens.RefreshToken));
        var unknownLogout = await _sut.LogoutAsync(userId, new LogoutRequest("does-not-exist"));
        var refreshAfterLogout = await _sut.RefreshAsync(userId, new RefreshTokenRequest(tokens.RefreshToken));

        Assert.True(firstLogout.IsSuccess);
        Assert.True(secondLogout.IsSuccess);
        Assert.True(unknownLogout.IsSuccess);
        Assert.False(refreshAfterLogout.IsSuccess);
        Assert.Equal(ErrorType.Unauthorized, refreshAfterLogout.ErrorType);
        Assert.True(_refreshTokenRepository.Tokens.Single().IsRevoked);
    }
}
