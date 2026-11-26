using System.Text.Json.Serialization;
using ClinicSpace.Application.DTO;
using ClinicSpace.Application.Exceptions;
using ClinicSpace.Application.Interfaces;
using ClinicSpace.Domain.Enums;
using ClinicSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicSpace.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ClinicSpaceDbContext _dbContext;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(ClinicSpaceDbContext dbContext, ILogger<UserRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    
    public async Task<UserResponse> AddAsync(UserRequest request, CancellationToken cancellationToken)
    {
        var user = new Domain.Entities.User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailId = request.EmailId,
            Role = request.Role,
            Password = request.Password
        };

        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var userResponse = new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            EmailId = user.EmailId,
            Role = user.Role,
            RoleDescription = Enum.GetName(typeof(UserRole), user.Role) ?? throw new InvalidOperationException($"Unknown user role value: {user.Role}"),
            StatusDescription = Enum.GetName(typeof(UserStatus), user.Status) ?? throw new InvalidOperationException($"Unknown user status value: {user.Status}"),
            Status = user.Status
        };
        return userResponse;

    }

    public async Task<UserResponse> GetByIdAsync(string userId, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving user for user {UserId}", userId);
        var user = await _dbContext.Users.FindAsync(userId, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("User with ID {UserId} not found.", userId);
            throw new ResourceNotFoundException($"User {userId} not found.");
        }

        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            EmailId = user.EmailId,
            Role = user.Role,
            RoleDescription = Enum.GetName(typeof(UserRole), user.Role) ?? throw new InvalidOperationException($"Unknown user role value: {user.Role}"),
            StatusDescription = Enum.GetName(typeof(UserStatus), user.Status) ?? throw new InvalidOperationException($"Unknown user status value: {user.Status}"),
            Status = user.Status
        };
    }

    public async Task<List<UserResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var users = await _dbContext.Users.ToListAsync(cancellationToken);
        var userResponses = users.Select(user => new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            EmailId = user.EmailId,
            Role = user.Role,
            RoleDescription = Enum.GetName(typeof(UserRole), user.Role) ?? throw new InvalidOperationException($"Unknown user role value: {user.Role}"),
            StatusDescription = Enum.GetName(typeof(UserStatus), user.Status) ?? throw new InvalidOperationException($"Unknown user status value: {user.Status}"),
            Status = user.Status
        }).ToList();

        return userResponses;
    }

    public async Task<UserResponse> GetLoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = _dbContext.Users.FirstOrDefault(u => u.EmailId == request.EmailId && u.Password == request.Password) ?? throw new AuthenticationFailedException("Invalid email or password.");
        if (user.Status == UserStatus.Inactive)
            throw new AuthenticationFailedException("User is inactive.");

        var userResponse = new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            EmailId = user.EmailId,
            Role = user.Role,
            RoleDescription = Enum.GetName(typeof(UserRole), user.Role) ?? throw new InvalidOperationException($"Unknown user role value: {user.Role}"),
            StatusDescription = Enum.GetName(typeof(UserStatus), user.Status) ?? throw new InvalidOperationException($"Unknown user status value: {user.Status}"),
            Status = user.Status
        };
        return userResponse;
    }
}