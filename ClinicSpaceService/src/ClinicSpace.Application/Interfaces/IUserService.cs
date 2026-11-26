using ClinicSpace.Application.DTO;

namespace ClinicSpace.Application.Interfaces;
public interface IUserService{
    Task<UserResponse> CreateUserAsync(
        UserRequest request,
        CancellationToken cancellationToken);
    
    Task<UserResponse> GetUserByIdAsync(
        string userId,
        CancellationToken cancellationToken);
    
    Task<List<UserResponse>> GetAllUsersAsync(
        CancellationToken cancellationToken);

    Task<UserResponse> GetLoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);
}