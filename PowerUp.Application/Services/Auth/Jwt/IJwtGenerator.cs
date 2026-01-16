using PowerUp.Domain.Enums;
using PowerUp.Domain.Enums.User;

namespace PowerUp.Application.Services.Auth.Jwt;

public interface IJwtGenerator
{
    string GenerateToken(string email, UserRole role);
}