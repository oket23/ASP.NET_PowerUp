using System.Runtime.Serialization;

namespace PowerUp.Domain.Enums.Subscription;

public enum SubscriptionTier
{
    [EnumMember(Value = "free")]
    Free = 0,
    [EnumMember(Value = "basic")]
    Basic = 1,
    [EnumMember(Value = "premium")]
    Premium = 2,
    [EnumMember(Value = "premium_plus")]
    PremiumPlus = 3,
}