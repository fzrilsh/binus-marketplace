using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories;

public class NotificationRepository
{
    private readonly BinusMarketplaceDbContext _db;

    public NotificationRepository(BinusMarketplaceDbContext db)
    {
        _db = db;
    }

    public async Task<(int UnreadCount, List<Notification> Items)> GetForRecipientAsync(
        string idRecipient,
        CancellationToken cancellationToken)
    {
        var baseQuery = _db.Notifications
            .AsNoTracking()
            .Where(x => x.Stsrc && x.IdRecipient == idRecipient);

        var unreadCount = await baseQuery.CountAsync(x => !x.IsRead, cancellationToken);

        var items = await baseQuery
            .Include(x => x.Sender)
            .Include(x => x.Product)
                .ThenInclude(p => p.Images)
            .OrderByDescending(x => x.Datein)
            .Take(20)
            .ToListAsync(cancellationToken);

        return (unreadCount, items);
    }

    public Task<Notification?> FindTrackedAsync(string idNotification, string idRecipient, CancellationToken cancellationToken)
    {
        return _db.Notifications.FirstOrDefaultAsync(
            x => x.IdNotification == idNotification && x.IdRecipient == idRecipient && x.Stsrc,
            cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
