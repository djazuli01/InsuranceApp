using InsuranceApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsuranceApp.Api.Controllers;

/// <summary>
/// Provides service health and environment status endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IHostEnvironment _environment;

    public HealthController(ApplicationDbContext dbContext, IHostEnvironment environment)
    {
        _dbContext = dbContext;
        _environment = environment;
    }

    /// <summary>
    /// Returns the API status and checks PostgreSQL connectivity.
    /// </summary>
    /// <response code="200">The API is running (check the database field for DB connectivity).</response>
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<HealthStatusResponse>> Get(CancellationToken cancellationToken)
    {
        bool canConnect;
        try
        {
            canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            canConnect = false;
        }

        var response = new HealthStatusResponse(
            Status: canConnect ? "Healthy" : "Degraded",
            Database: canConnect ? "Connected" : "Unreachable",
            Environment: _environment.EnvironmentName,
            TimestampUtc: DateTimeOffset.UtcNow);

        return Ok(response);
    }
}

/// <summary>
/// Represents the current API and database health status.
/// </summary>
public sealed record HealthStatusResponse(
    string Status,
    string Database,
    string Environment,
    DateTimeOffset TimestampUtc);
