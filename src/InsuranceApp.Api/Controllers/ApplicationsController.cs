using InsuranceApp.Api.Extensions;
using InsuranceApp.Application.Applications.DTOs;
using InsuranceApp.Application.Applications.Services;
using InsuranceApp.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApp.Api.Controllers;

/// <summary>
/// Manages insurance applications (CRUD, pagination, filtering, and sorting).
/// </summary>
[ApiController]
[Authorize]
[Route("api/applications")]
[Produces("application/json")]
public class ApplicationsController : ControllerBase
{
    private readonly IInsuranceApplicationService _applicationService;

    public ApplicationsController(IInsuranceApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    /// <summary>
    /// Creates a new insurance application with initial status Submitted.
    /// </summary>
    /// <param name="request">Application details (status cannot be set on create).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Application created successfully.</response>
    /// <response code="400">Validation failed (missing fields, invalid length, or invalid premium).</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="409">An application with the same application number already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<ApplicationResponse>> Create(
        [FromBody] CreateApplicationRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.CreateAsync(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Retrieves a paginated list of insurance applications with optional status filter and date sorting.
    /// </summary>
    /// <param name="query">Pagination, status filter, and sort query parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns the paginated list of applications.</response>
    /// <response code="400">Invalid query parameters.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<ApplicationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<ApplicationResponse>>> GetAll(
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

    /// <summary>
    /// Retrieves a single insurance application by its UUID.
    /// </summary>
    /// <param name="id">The application UUID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns the matching application.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="404">No application exists with the specified ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<ApplicationResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.GetByIdAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Updates an existing insurance application. Any valid status can be updated to any other valid status.
    /// </summary>
    /// <param name="id">The application UUID.</param>
    /// <param name="request">Updated application details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Application updated successfully.</response>
    /// <response code="400">Validation failed or status value is invalid.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="404">No application exists with the specified ID.</response>
    /// <response code="409">Another application already uses the requested application number.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<ApplicationResponse>> Update(
        Guid id,
        [FromBody] UpdateApplicationRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.UpdateAsync(id, request, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Deletes an existing insurance application and its associated images.
    /// </summary>
    /// <param name="id">The application UUID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">Application deleted successfully.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="404">No application exists with the specified ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _applicationService.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return NoContent();
    }
}
