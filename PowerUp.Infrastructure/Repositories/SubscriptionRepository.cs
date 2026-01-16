using Microsoft.EntityFrameworkCore;
using PowerUp.Domain.Abstarctions.Repositories;
using PowerUp.Domain.Enums.Subscription;
using PowerUp.Domain.Models.Subscriptions;
using PowerUp.Infrastructure.Repositories.Base;

namespace PowerUp.Infrastructure.Repositories;

public class SubscriptionRepository : RepositoryBase<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(PowerUpContext context) : base(context)
    {
    }
    
    public async Task<Subscription?> GetUserActiveSubscriptionAsync(int userId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await Set<Subscription>()
            .Where(s => s.UserId == userId && s.EndDate > now) 
            .OrderByDescending(s => s.EndDate) 
            .FirstOrDefaultAsync(cancellationToken);
    }
    
    public async Task<bool> HasActiveSubscriptionAsync(int userId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await Set<Subscription>()
            .AnyAsync(s => s.UserId == userId && s.EndDate > now, cancellationToken);
    }
    
    public async Task<List<Subscription>> GetFullHistoryByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        return await Set<Subscription>().Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<List<Subscription>> GetSubscriptionsForRenewalAsync(DateTime expirationDate, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await Set<Subscription>()
            .Where(s => s.IsAutoRenewal && s.EndDate > now && s.EndDate <= expirationDate)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<List<Subscription>> GetExpiringSubscriptionsAsync(DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        return await Set<Subscription>()
            .Where(s => s.EndDate >= from && s.EndDate <= to)
            .Include(s => s.User) 
            .ToListAsync(cancellationToken);
    }
    
    public async Task<List<Subscription>> GetActiveSubscriptionsByTierAsync(SubscriptionTier tier, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await Set<Subscription>()
            .Where(s => s.Tier == tier && s.EndDate > now)
            .Include(s => s.User)
            .ToListAsync(cancellationToken);
    }
}