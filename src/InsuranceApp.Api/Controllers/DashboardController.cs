using InsuranceApp.Api.Extensions;
using InsuranceApp.Application.Applications.DTOs;
using InsuranceApp.Application.Applications.Services;
using InsuranceApp.Application.Common;
using InsuranceApp.Application.Dashboard.DTOs;
using InsuranceApp.Application.Dashboard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApp.Api.Controllers;

/// <summary>
/// Provides public dashboard summary and paginated listing endpoints (no login required).
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/dashboard")]
[Produces("application/json")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly IInsuranceApplicationService _applicationService;

    public DashboardController(
        IDashboardService dashboardService,
        IInsuranceApplicationService applicationService)
    {
        _dashboardService = dashboardService;
        _applicationService = applicationService;
    }

    /// <summary>
    /// Returns aggregate counts for all applications and by status.
    /// </summary>
    /// <response code="200">Returns total, Submitted, Underwriting, Approved, and Rejected counts.</response>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await _dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }

    /// <summary>
    /// Returns a paginated, filtered, and sorted list of applications for the public dashboard.
    /// </summary>
    /// <param name="query">Pagination, status filter, and sort query parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns the paginated list of applications.</response>
    /// <response code="400">Invalid query parameters.</response>
    [HttpGet("applications")]
    [ProducesResponseType(typeof(PagedResponse<ApplicationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<ApplicationResponse>>> GetApplications(
        [FromQuery] ApplicationQueryParameters query,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.GetPagedAsync(query, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return Ok(result.Value);
    }
}
