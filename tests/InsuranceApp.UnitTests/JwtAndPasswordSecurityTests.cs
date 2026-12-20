using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InsuranceApp.Application.Common.Options;
using InsuranceApp.Domain.Entities;
using InsuranceApp.Infrastructure.Security;
using InsuranceApp.UnitTests.Fakes;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace InsuranceApp.UnitTests;

public class JwtAndPasswordSecurityTests
{
    private const string ValidKey = "a-very-strong-test-signing-key-with-more-than-32-chars!";
    private const string Issuer = "InsuranceApp";
    private const string Audience = "InsuranceApp.Client";

    private static TokenValidationParameters BuildValidationParams(string signingKey = ValidKey) => new()
    {
        ValidateIssuer = true,
        ValidIssuer = Issuer,
        ValidateAudience = true,
        ValidAudience = Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
    };

    [Fact]
    public void BCryptPasswordHasher_ProducesSaltedHashAndVerifiesCorrectly()
    {
        var hasher = new BCryptPasswordHasher();

        var hash1 = hasher.Hash("Password123");
        var hash2 = hasher.Hash("Password123");

        Assert.NotEqual("Password123", hash1);
        Assert.NotEqual(hash1, hash2); // unique random salt each time
        Assert.True(hasher.Verify("Password123", hash1));
        Assert.False(hasher.Verify("WrongPassword1", hash1));
        Assert.False(hasher.Verify("Password123", "not-a-valid-bcrypt-hash"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("too-short-signing-key")]
    public void JwtTokenService_WithMissingOrShortKey_ThrowsOnConstruction(string badKey)
    {
        var options = Options.Create(new JwtOptions
        {
            Issuer = Issuer,
            Audience = Audience,
            SigningKey = badKey
        });

        Assert.Throws<InvalidOperationException>(() =>
            new JwtTokenService(options, new FakeDateTimeProvider()));
    }

    [Fact]
    public void GenerateAccessToken_ValidatesIssuerAudienceSignatureLifetimeAndTokenUse()
    {
        var clock = new FakeDateTimeProvider(DateTimeOffset.UtcNow);
        var options = Options.Create(new JwtOptions
        {
            Issuer = Issuer,
            Audience = Audience,
            SigningKey = ValidKey,
            AccessTokenMinutes = 15,
            RefreshTokenDays = 7
        });

        var service = new JwtTokenService(options, clock);
        var user = new User { Id = Guid.NewGuid(), Username = "john.doe" };

        var accessToken = service.GenerateAccessToken(user);
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };

        var principal = handler.ValidateToken(accessToken.Token, BuildValidationParams(), out var validated);
        Assert.NotNull(validated);
        Assert.Equal(user.Id.ToString(), principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value);
        Assert.Equal(user.Username, principal.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value);
        Assert.Equal(
            JwtOptions.AccessTokenUseValue,
            principal.FindFirst(JwtOptions.AccessTokenUseClaim)?.Value);
    }

    [Fact]
    public void ValidateToken_WithTamperedSignatureOrWrongKey_Fails()
    {
        var clock = new FakeDateTimeProvider(DateTimeOffset.UtcNow);
        var service = new JwtTokenService(
            Options.Create(new JwtOptions
            {
                Issuer = Issuer,
                Audience = Audience,
                SigningKey = ValidKey,
                AccessTokenMinutes = 15
            }),
            clock);

        var token = service.GenerateAccessToken(new User { Id = Guid.NewGuid(), Username = "alice" }).Token;
        var handler = new JwtSecurityTokenHandler();

        Assert.ThrowsAny<SecurityTokenException>(() =>
            handler.ValidateToken(
                token,
                BuildValidationParams("different-signing-key-that-is-also-at-least-32-chars!!"),
                out _));

        var parts = token.Split('.');
        var tampered = $"{parts[0]}.{parts[1]}.tamperedSignature";
        Assert.ThrowsAny<SecurityTokenException>(() =>
            handler.ValidateToken(tampered, BuildValidationParams(), out _));
    }

    [Fact]
    public void ValidateToken_WithExpiredToken_ThrowsSecurityTokenExpiredException()
    {
        var pastTime = DateTime.UtcNow.AddMinutes(-30);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ValidKey)),
            SecurityAlgorithms.HmacSha256);

        var expiredJwt = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString()),
                new Claim(JwtOptions.AccessTokenUseClaim, JwtOptions.AccessTokenUseValue)
            ],
            notBefore: pastTime,
            expires: pastTime.AddMinutes(15),
            signingCredentials: credentials);

        var handler = new JwtSecurityTokenHandler();
        var encoded = handler.WriteToken(expiredJwt);

        Assert.Throws<SecurityTokenExpiredException>(() =>
            handler.ValidateToken(encoded, BuildValidationParams(), out _));
    }

    [Fact]
    public void GenerateRefreshToken_ReturnsUniqueOpaqueTokensAndDeterministicHash()
    {
        var service = new JwtTokenService(
            Options.Create(new JwtOptions
            {
                Issuer = Issuer,
                Audience = Audience,
                SigningKey = ValidKey
            }),
            new FakeDateTimeProvider());

        var tokenA = service.GenerateRefreshToken();
        var tokenB = service.GenerateRefreshToken();

        Assert.NotEqual(tokenA, tokenB);
        Assert.DoesNotContain(".", tokenA); // opaque, not a JWT
        Assert.Equal(service.HashRefreshToken(tokenA), service.HashRefreshToken(tokenA));
        Assert.NotEqual(service.HashRefreshToken(tokenA), service.HashRefreshToken(tokenB));
    }
}
