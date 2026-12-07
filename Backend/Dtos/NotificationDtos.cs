namespace BinusMarketplace.Api.Dtos;

public record NotificationItemDto(
    string IdNotification,
    string IdProduct,
    string ProductName,
    string ProductThumbnailUrl,
    string SenderName,
    string? SenderAvatarUrl,
    string MessagePreview,
    bool IsRead,
    DateTime CreatedAt);

public record NotificationListResponse(
    int UnreadCount,
    List<NotificationItemDto> Items);
