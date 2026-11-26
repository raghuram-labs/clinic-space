using System.Security.Claims;
using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.API.Controllers;

[ApiController]
[Authorize]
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

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var query = new SpaceRequestListRequest { UserId = userId };
            
        var responses = await spaceRequestService.GetRequestsByUserAsync(query, cancellationToken);
        
        return Ok(responses);
    }

    [HttpGet("all")]
    [ProducesResponseType<List<SpaceRequestListResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<SpaceRequestListResponse>>> GetAllRequests(
        CancellationToken cancellationToken)
    {
        var responses = await spaceRequestService.GetAllRequestsAsync(cancellationToken);
        return Ok(responses);
    }

    [HttpPut("update-status")]
    [ProducesResponseType<SpaceRequestActionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SpaceRequestActionResponse>> UpdateRequestStatus(
        [FromBody] SpaceRequestActionRequest request,
        CancellationToken cancellationToken)
    {
        var response = await spaceRequestService.UpdateRequestStatusAsync(request, cancellationToken);
        return Ok(response);
    }
}
