using PowerUp.Domain.Enums.User;

namespace PowerUp.Application.Services.Users;

public class UpdateUserRequest
{
    public required string NickName { get; set; }
    public required DateTime DateOfBirth { get; set; }
    public required UserGender Gender { get; set; }
}