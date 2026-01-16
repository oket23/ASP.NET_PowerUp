using PowerUp.Domain.Enums.Subscription;
using PowerUp.Domain.Models.Base;
using PowerUp.Domain.Models.Users;

namespace PowerUp.Domain.Models.Subscriptions;

public class Subscription : BaseEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; } 

    public SubscriptionTier Tier { get; set; }
    public SubscriptionPeriod Period { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public decimal Price { get; set; }
    
    public bool IsAutoRenewal { get; set; }
}