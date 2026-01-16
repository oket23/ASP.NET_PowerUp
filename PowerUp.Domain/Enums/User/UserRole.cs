using System.Runtime.Serialization;

namespace PowerUp.Domain.Enums.User;

public enum UserRole
{
    [EnumMember(Value = "user")]
    User = 1,
    [EnumMember(Value = "admin")]
    Admin = 2
}