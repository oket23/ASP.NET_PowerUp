using PowerUp.Domain.Enums;
using PowerUp.Domain.Enums.User;

namespace PowerUp.Domain.Requests.Users;

public sealed class UserRequest : PaginationBase
{
    public int? Id { get; set; }
    public string? Email { get; set; }
    public string? NickName { get; set; }
    public UserRole? Role { get; set; }
    public UserGender? Gender { get; set; }
    public DateTime? BornFrom { get; set; }
    public DateTime? BornTo { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
}