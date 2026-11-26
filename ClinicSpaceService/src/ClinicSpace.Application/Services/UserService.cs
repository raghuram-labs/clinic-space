using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Interfaces;

namespace ClinicSpace.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> CreateUserAsync(UserRequest request, CancellationToken cancellationToken)
    {
        var userResponse = await _userRepository.AddAsync(request, cancellationToken);
        return userResponse;
    }

    public async Task<UserResponse> GetUserByIdAsync(string userId, CancellationToken cancellationToken)
    {
        var userResponse = await _userRepository.GetByIdAsync(userId, cancellationToken);
        return userResponse;
    }

    public async Task<List<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users;
    }

    public async Task<UserResponse> GetLoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var userResponse = await _userRepository.GetLoginAsync(request, cancellationToken);
        return userResponse;
    }
}