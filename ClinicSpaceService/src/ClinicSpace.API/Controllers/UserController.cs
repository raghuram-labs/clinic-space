using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;
using ClinicSpace.API.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/user")]
public class UserController(IUserService userService, IJwtTokenService tokenService) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserResponse>> CreateUser(
        [FromBody] UserRequest request,
        CancellationToken cancellationToken)
    {
        var response = await userService.CreateUserAsync(request, cancellationToken);
        return CreatedAtAction(nameof(CreateUser), response);
    }

    [HttpGet("{userId}")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserResponse>> GetUserById(
        [FromRoute] string userId,
        CancellationToken cancellationToken)
    {
        var response = await userService.GetUserByIdAsync(userId, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType<List<UserResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<UserResponse>>> GetAllUsers(
        CancellationToken cancellationToken)
    {
        var response = await userService.GetAllUsersAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoginResponse>> GetLogin(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await userService.GetLoginAsync(request, cancellationToken);
        return Ok(tokenService.CreateToken(response));
    }
}