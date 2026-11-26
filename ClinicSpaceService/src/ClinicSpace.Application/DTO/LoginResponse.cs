namespace ClinicSpace.Application.DTO;

/// <summary>Contains the bearer token and authenticated user details returned after login.</summary>
public sealed record LoginResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt,
    UserResponse User);
