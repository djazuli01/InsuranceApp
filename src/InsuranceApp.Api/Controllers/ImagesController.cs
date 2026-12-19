using InsuranceApp.Api.Extensions;
using InsuranceApp.Application.Common;
using InsuranceApp.Application.Images.DTOs;
using InsuranceApp.Application.Images.Services;
using InsuranceApp.Application.Images.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceApp.Api.Controllers;

/// <summary>
/// Manages supporting images (JPG, JPEG, PNG up to 5 MB) stored in PostgreSQL BYTEA.
/// </summary>
[ApiController]
[Authorize]
[Route("api")]
public class ImagesController : ControllerBase
{
    private readonly IApplicationImageService _imageService;

    public ImagesController(IApplicationImageService imageService)
    {
        _imageService = imageService;
    }

    /// <summary>
    /// Uploads a JPG, JPEG, or PNG image (max 5 MB) for an insurance application.
    /// Actual file content (magic bytes) is validated, not just the file extension.
    /// </summary>
    /// <param name="id">The application UUID.</param>
    /// <param name="file">Multipart form-data file field named 'file'.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Image uploaded and stored in PostgreSQL.</response>
    /// <response code="400">Missing file, unsupported extension, or invalid image content.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="404">No application exists with the specified ID.</response>
    /// <response code="413">Image exceeds the 5 MB maximum file size.</response>
    [HttpPost("applications/{id:guid}/images")]
    [Consumes("multipart/form-data")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ApplicationImageResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status413PayloadTooLarge, "application/problem+json")]
    public async Task<ActionResult<ApplicationImageResponse>> Upload(
        Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        byte[]? data = null;
        var fileLength = file?.Length ?? 0;

        // Avoid buffering oversized uploads into memory; service returns 404 (if app missing) or 413.
        if (file is not null && fileLength > 0 && fileLength <= ImageValidation.MaxFileSizeBytes)
        {
            using var memoryStream = new MemoryStream((int)fileLength);
            await file.CopyToAsync(memoryStream, cancellationToken);
            data = memoryStream.ToArray();
        }

        var result = await _imageService.UploadAsync(id, file?.FileName, fileLength, data, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return CreatedAtAction(nameof(GetContent), new { imageId = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Lists image metadata associated with an insurance application.
    /// </summary>
    /// <param name="id">The application UUID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns the list of image metadata wrapped in a data array.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="404">No application exists with the specified ID.</response>
    [HttpGet("applications/{id:guid}/images")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ListResponse<ApplicationImageResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<ListResponse<ApplicationImageResponse>>> GetByApplicationId(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _imageService.GetByApplicationIdAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Retrieves the binary content of an uploaded image.
    /// </summary>
    /// <param name="imageId">The image UUID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns the raw image binary content with its MIME content type.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="404">No image exists with the specified ID.</response>
    [HttpGet("images/{imageId:guid}")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "image/jpeg", "image/png")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> GetContent(
        Guid imageId,
        CancellationToken cancellationToken)
    {
        var result = await _imageService.GetContentAsync(imageId, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(result.Value!.Data, result.Value.ContentType);
    }

    /// <summary>
    /// Deletes an uploaded image by its UUID.
    /// </summary>
    /// <param name="imageId">The image UUID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">Image deleted successfully.</response>
    /// <response code="401">Access token is missing or invalid.</response>
    /// <response code="404">No image exists with the specified ID.</response>
    [HttpDelete("images/{imageId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(
        Guid imageId,
        CancellationToken cancellationToken)
    {
        var result = await _imageService.DeleteAsync(imageId, cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result);
        }

        return NoContent();
    }
}
