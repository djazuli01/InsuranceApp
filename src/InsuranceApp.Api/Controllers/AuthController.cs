using InsuranceApp.Api.Extensions;
using InsuranceApp.Api.RateLimiting;
using InsuranceApp.Application.Auth.DTOs;
using InsuranceApp.Application.Auth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace InsuranceApp.Api.Controllers;

/// <summary>
/// Handles user registration and authentication.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user account. Does not return credentials or tokens.
    /// </summary>
    /// <param name="request">The username and password for the new account.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">User registered successfully.</response>
    /// <response code="400">Validation failed (missing fields, invalid username, or weak password).</response>
    /// <response code="409">Username already exists (case-insensitive).</response>
    /// <response code="429">Too many registration requests from this client.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Register)]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests, "application/problem+json")]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromBody] RegisterRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    /// <summary>
    /// Authenticates a user and returns a JWT access token and an opaque refresh token.
    /// </summary>
    /// <param name="request">The user's login credentials.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Authentication succeeded; returns access token, refresh token, and expiry.</response>
    /// <response code="400">Validation failed (missing username or password).</response>
    /// <response code="401">Invalid username or password.</response>
    /// <response code="429">Too many login requests from this client.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests, "application/problem+json")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return Ok(result.Value);
    }
}
