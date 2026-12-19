using InsuranceApp.Application.Auth.DTOs;
using InsuranceApp.Application.Auth.Validation;
using InsuranceApp.Application.Common;
using InsuranceApp.Application.Common.Exceptions;
using InsuranceApp.Application.Common.Interfaces;
using InsuranceApp.Domain.Entities;

namespace InsuranceApp.Application.Auth.Services;

public sealed class AuthService : IAuthService
{
    public const string InvalidCredentialsMessage = "Invalid username or password.";

    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Result<RegisterResponse>> RegisterAsync(
        RegisterRequest? request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = AuthValidation.ValidateRegister(request);
        if (validationErrors.Count > 0)
        {
            return Result<RegisterResponse>.ValidationFailure(validationErrors);
        }

        var username = request!.Username!;
        var password = request.Password!;
        var normalizedUsername = AuthValidation.NormalizeUsername(username);

        if (await _userRepository.ExistsByNormalizedUsernameAsync(normalizedUsername, cancellationToken))
        {
            return Result<RegisterResponse>.Conflict("Username is already taken.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            NormalizedUsername = normalizedUsername,
            PasswordHash = _passwordHasher.Hash(password),
            CreatedAt = _dateTimeProvider.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateResourceException)
        {
            return Result<RegisterResponse>.Conflict("Username is already taken.");
        }

        return Result<RegisterResponse>.Success(new RegisterResponse(user.Id, user.Username));
    }

    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest? request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = AuthValidation.ValidateLogin(request);
        if (validationErrors.Count > 0)
        {
            return Result<LoginResponse>.ValidationFailure(validationErrors);
        }

        var username = request!.Username!;
        var password = request.Password!;
        var normalizedUsername = AuthValidation.NormalizeUsername(username);

        var user = await _userRepository.GetByNormalizedUsernameAsync(normalizedUsername, cancellationToken);
        if (user is null)
        {
            // Perform a dummy verification to keep response timing consistent with existing users.
            _passwordHasher.VerifyDummy(password);
            return Result<LoginResponse>.Unauthorized(InvalidCredentialsMessage);
        }

        if (!_passwordHasher.Verify(password, user.PasswordHash))
        {
            return Result<LoginResponse>.Unauthorized(InvalidCredentialsMessage);
        }

        var now = _dateTimeProvider.UtcNow;
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshTokenRaw = _tokenService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = _tokenService.HashRefreshToken(refreshTokenRaw),
            CreatedAt = now,
            ExpiresAt = now.Add(_tokenService.RefreshTokenLifetime)
        };

        await _refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<LoginResponse>.Success(
            new LoginResponse(accessToken.Token, refreshTokenRaw, accessToken.ExpiresAt));
    }
}
