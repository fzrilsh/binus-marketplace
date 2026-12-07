namespace BinusMarketplace.Api.Dtos;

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
