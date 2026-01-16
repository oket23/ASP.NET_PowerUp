using PowerUp.Domain.Enums.Subscription;
using PowerUp.Domain.Models.Subscriptions;

namespace PowerUp.Domain.Abstarctions.Repositories;

public interface ISubscriptionRepository
{
    void Add(Subscription subscription);
    void Update(Subscription subscription);
    void Delete(Subscription subscription);
    ValueTask<Subscription?> GetById(int id, CancellationToken cancellationToken);
    
    Task<Subscription?> GetUserActiveSubscriptionAsync(int userId, CancellationToken cancellationToken);
    Task<bool> HasActiveSubscriptionAsync(int userId, CancellationToken cancellationToken);
    Task<List<Subscription>> GetFullHistoryByUserIdAsync(int userId, CancellationToken cancellationToken);
    Task<List<Subscription>> GetSubscriptionsForRenewalAsync(DateTime expirationDate, CancellationToken cancellationToken);
    Task<List<Subscription>> GetExpiringSubscriptionsAsync(DateTime from, DateTime to, CancellationToken cancellationToken);
    Task<List<Subscription>> GetActiveSubscriptionsByTierAsync(SubscriptionTier tier, CancellationToken cancellationToken);

}