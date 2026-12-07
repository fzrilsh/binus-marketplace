namespace BinusMarketplace.WebClient.Models;

public record RegisterRequest(
    string Username,
    string FirstName,
    string LastName,
    string Password,
    string? ConfirmPassword,
    string BirthDate,
    string Gender,
    string PhoneNumber,
    string Address);

public record RegisterResponse(string IdUser, string Username);

public record LoginRequest(string Username, string Password);

public record LoginUser(
    string IdUser,
    string Username,
    string FirstName,
    string LastName,
    string? AvatarUrl);

public record LoginResponse(string Token, LoginUser User);

public record ProductCardDto(
    string IdProduct,
    string Name,
    decimal Price,
    string ThumbnailUrl,
    bool IsSold,
    DateTime CreatedAt);

public record PagedProductsResponse(
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages,
    List<ProductCardDto> Items);

public record ProductImageDto(string IdProductImage, string ImageUrl, int SortOrder);

public record SellerInfoDto(
    string IdUser,
    string FullName,
    string? AvatarUrl,
    DateTime? LastLoginAt);

public record CommentDto(
    string IdComment,
    string IdUser,
    string AuthorName,
    bool IsSeller,
    string Message,
    DateTime CreatedAt);

public record ProductDetailResponse(
    string IdProduct,
    string Name,
    decimal Price,
    string Description,
    bool IsSold,
    bool IsOwner,
    DateTime CreatedAt,
    List<ProductImageDto> Images,
    SellerInfoDto? Seller,
    List<CommentDto> Comments);

public record CreateProductResponse(string IdProduct, string Name);

public record UpdateProductResponse(string IdProduct, string Name);

public record CreateCommentRequest(string Message);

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

public record ProfileResponse(
    string IdUser,
    string Username,
    string FirstName,
    string LastName,
    string BirthDate,
    string Gender,
    string PhoneNumber,
    string Address,
    string? AvatarUrl,
    DateTime? LastLoginAt);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword);
