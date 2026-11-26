using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ClinicSpace.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<UserResponse> CreateUserAsync(UserRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Creating a new user for {request.FirstName} {request.LastName}", request.FirstName, request.LastName);
        var userResponse = await _userRepository.AddAsync(request, cancellationToken);
        return userResponse;
    }

    public async Task<UserResponse> GetUserByIdAsync(string userId, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Retrieving user for user ID: {userId}", userId);
        var userResponse = await _userRepository.GetByIdAsync(userId, cancellationToken);
        return userResponse;
    }

    public async Task<List<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving all users");
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users;
    }

    public async Task<UserResponse> GetLoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Verify Login for user email: {request.EmailId}", request.EmailId);
        var userResponse = await _userRepository.GetLoginAsync(request, cancellationToken);
        return userResponse;
    }
}