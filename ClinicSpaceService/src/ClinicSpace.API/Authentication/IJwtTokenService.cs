using ClinicSpace.Application.DTO;

namespace ClinicSpace.API.Authentication;

public interface IJwtTokenService
{
    LoginResponse CreateToken(UserResponse user);
}
