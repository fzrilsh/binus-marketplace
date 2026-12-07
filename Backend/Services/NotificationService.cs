using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Repositories;

namespace BinusMarketplace.Api.Services;

public class NotificationService
{
    private readonly NotificationRepository _notifications;

    public NotificationService(NotificationRepository notifications)
    {
        _notifications = notifications;
    }

    public async Task<NotificationListResponse> GetMyNotificationsAsync(
        string currentUserId,
        CancellationToken cancellationToken)
    {
        var (unreadCount, items) = await _notifications.GetForRecipientAsync(currentUserId, cancellationToken);

        var mapped = items.Select(x =>
        {
            var thumb = x.Product.Images
                .OrderBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .FirstOrDefault() ?? string.Empty;

            return new NotificationItemDto(
                x.IdNotification,
                x.IdProduct,
                x.Product.Name,
                thumb,
                $"{x.Sender.FirstName} {x.Sender.LastName}".Trim(),
                x.Sender.AvatarUrl,
                x.MessagePreview,
                x.IsRead,
                DateTime.SpecifyKind(x.Datein, DateTimeKind.Utc));
        }).ToList();

        return new NotificationListResponse(unreadCount, mapped);
    }

    public async Task MarkReadAsync(
        string idNotification,
        string currentUserId,
        CancellationToken cancellationToken)
    {
        var item = await _notifications.FindTrackedAsync(idNotification, currentUserId, cancellationToken);
        if (item is null)
        {
            throw new NotFoundException("Notifikasi tidak ditemukan.");
        }

        if (!item.IsRead)
        {
            item.IsRead = true;
            await _notifications.SaveChangesAsync(cancellationToken);
        }
    }
}
