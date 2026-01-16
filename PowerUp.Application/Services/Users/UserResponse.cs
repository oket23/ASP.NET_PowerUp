using PowerUp.Domain.Enums;
using PowerUp.Domain.Enums.User;

namespace PowerUp.Application.Services.Users;

public class UserResponse
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string NickName { get; set; }
    public required DateTime DateOfBirth { get; set; }
    public required UserGender Gender { get; set; }
    public UserRole Role { get; set; }
}