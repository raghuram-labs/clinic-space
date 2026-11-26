using ClinicSpace.Application.DTO;

namespace ClinicSpace.Application.Interfaces;
public interface IUserRepository
{
    Task<UserResponse> AddAsync(
        UserRequest request,
        CancellationToken cancellationToken);
    
    Task<UserResponse> GetByIdAsync(
        string userId,
        CancellationToken cancellationToken);
    
    Task<List<UserResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<UserResponse> GetLoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);
}