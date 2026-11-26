using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.API.Controllers;

[ApiController]
[Route("api/v1/space-request")]
public sealed class SpaceRequestController(ISpaceRequestService spaceRequestService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<SpaceRequestCreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SpaceRequestCreatedResponse>> Create(
        [FromBody] CreateSpaceRequestRequest request,
        CancellationToken cancellationToken)
    {
        var response = await spaceRequestService.CreateRequestAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(GetByUser),
            new { userId = request.RequestedBy },
            response);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SpaceRequestListResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<SpaceRequestListResponse>>> GetByUser(
        [FromQuery] SpaceRequestListRequest queryParameters,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(queryParameters.UserId))
        {
            ModelState.AddModelError(nameof(queryParameters.UserId), "A non-empty userId is required.");
            return ValidationProblem(ModelState);
        }

        var responses = await spaceRequestService.GetRequestsByUserAsync(queryParameters, cancellationToken);
        return Ok(responses);
    }
}
