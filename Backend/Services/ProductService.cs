using System.Globalization;
using System.Text.RegularExpressions;
using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Repositories;

namespace BinusMarketplace.Api.Services;

public partial class ProductService
{
    private const int MinPhotos = 1;
    private const int MaxPhotos = 10;
    private const int MaxDescriptionLength = 2000;

    private readonly ProductRepository _products;
    private readonly FileStorageService _storage;

    public ProductService(ProductRepository products, FileStorageService storage)
    {
        _products = products;
        _storage = storage;
    }

    public async Task<PagedProductsResponse> GetMyListingsAsync(
        string currentUserId,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var normalizedPage = page < 1 ? 1 : page;
        var normalizedSize = pageSize < 1 ? 4 : Math.Min(pageSize, 30);

        var (totalItems, items) = await _products.GetPagedMyListingsAsync(
            currentUserId,
            search,
            normalizedPage,
            normalizedSize,
            cancellationToken);

        var totalPages = totalItems == 0 ? 1 : (int)Math.Ceiling(totalItems / (double)normalizedSize);
        return new PagedProductsResponse(
            normalizedPage,
            normalizedSize,
            totalItems,
            totalPages,
            items.Select(MapCard).ToList());
    }

    public async Task<PagedProductsResponse> GetMarketplaceAsync(
        string currentUserId,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var normalizedPage = page < 1 ? 1 : page;
        var normalizedSize = pageSize < 1 ? 4 : Math.Min(pageSize, 30);

        var (totalItems, items) = await _products.GetPagedMarketplaceAsync(
            currentUserId,
            search,
            normalizedPage,
            normalizedSize,
            cancellationToken);

        var totalPages = totalItems == 0 ? 1 : (int)Math.Ceiling(totalItems / (double)normalizedSize);
        return new PagedProductsResponse(
            normalizedPage,
            normalizedSize,
            totalItems,
            totalPages,
            items.Select(MapCard).ToList());
    }

    public async Task<ProductDetailResponse> GetDetailAsync(
        string idProduct,
        string currentUserId,
        CancellationToken cancellationToken)
    {
        var product = await _products.FindDetailAsync(idProduct, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Produk tidak ditemukan.");
        }

        var isOwner = product.IdSeller == currentUserId;
        if (product.IsSold && !isOwner)
        {
            throw new NotFoundException("Produk sudah terjual atau tidak tersedia.");
        }

        var images = product.Images
            .OrderBy(x => x.SortOrder)
            .Select(x => new ProductImageDto(x.IdProductImage, x.ImageUrl, x.SortOrder))
            .ToList();

        SellerInfoDto? sellerInfo = isOwner
            ? null
            : new SellerInfoDto(
                product.Seller.IdUser,
                $"{product.Seller.FirstName} {product.Seller.LastName}".Trim(),
                product.Seller.AvatarUrl,
                product.Seller.LastLoginAt.HasValue
                    ? DateTime.SpecifyKind(product.Seller.LastLoginAt.Value, DateTimeKind.Utc)
                    : null);

        var comments = product.Comments
            .OrderBy(x => x.Datein)
            .Select(x => new CommentDto(
                x.IdComment,
                x.IdUser,
                $"{x.User.FirstName} {x.User.LastName}".Trim(),
                x.IdUser == product.IdSeller,
                x.Message,
                DateTime.SpecifyKind(x.Datein, DateTimeKind.Utc)))
            .ToList();

        return new ProductDetailResponse(
            product.IdProduct,
            product.Name,
            product.Price,
            product.Description,
            product.IsSold,
            isOwner,
            DateTime.SpecifyKind(product.Datein, DateTimeKind.Utc),
            images,
            sellerInfo,
            comments);
    }

    public async Task<CreateProductResponse> CreateAsync(
        string currentUserId,
        string? name,
        string? priceRaw,
        string? description,
        IFormFileCollection? photos,
        CancellationToken cancellationToken)
    {
        var cleanName = (name ?? string.Empty).Trim();
        var cleanDescription = (description ?? string.Empty).Trim();
        var parsedPrice = ValidateProductFields(cleanName, priceRaw, cleanDescription);

        var fileList = photos?.ToList() ?? new List<IFormFile>();
        if (fileList.Count < MinPhotos || fileList.Count > MaxPhotos)
        {
            throw new ValidationException("Unggah minimal 1 dan maksimal 10 foto produk.");
        }

        foreach (var file in fileList)
        {
            if (file.Length == 0 || !FileStorageService.IsAllowedImage(file))
            {
                throw new ValidationException("Format foto harus .jpg, .jpeg, atau .png.");
            }
        }

        var now = DateTime.UtcNow;
        var product = new Product
        {
            IdProduct = Guid.NewGuid().ToString(),
            IdSeller = currentUserId,
            Name = cleanName,
            Price = parsedPrice,
            Description = cleanDescription,
            IsSold = false,
            SoldAt = null,
            Stsrc = true,
            Datein = now,
            Userin = currentUserId
        };

        var savedUrls = new List<string>();
        try
        {
            var sortOrder = 0;
            foreach (var file in fileList)
            {
                var url = await _storage.SaveProductImageAsync(file, cancellationToken);
                savedUrls.Add(url);
                product.Images.Add(new ProductImage
                {
                    IdProductImage = Guid.NewGuid().ToString(),
                    IdProduct = product.IdProduct,
                    ImageUrl = url,
                    SortOrder = sortOrder++,
                    Stsrc = true,
                    Datein = now,
                    Userin = currentUserId
                });
            }

            await _products.AddAsync(product, cancellationToken);
            return new CreateProductResponse(product.IdProduct, product.Name);
        }
        catch
        {
            foreach (var url in savedUrls)
            {
                _storage.DeleteUploadIfLocal(url);
            }
            throw;
        }
    }

    public async Task<UpdateProductResponse> UpdateAsync(
        string idProduct,
        string currentUserId,
        string? name,
        string? priceRaw,
        string? description,
        List<string>? keepImageIds,
        IFormFileCollection? newPhotos,
        CancellationToken cancellationToken)
    {
        var product = await _products.FindTrackedWithImagesAsync(idProduct, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Produk tidak ditemukan.");
        }

        if (product.IdSeller != currentUserId)
        {
            throw new ForbiddenException("FORBIDDEN", "Anda tidak memiliki izin untuk mengubah produk ini.");
        }

        var cleanName = (name ?? string.Empty).Trim();
        var cleanDescription = (description ?? string.Empty).Trim();
        var parsedPrice = ValidateProductFields(cleanName, priceRaw, cleanDescription);

        var keepSet = new HashSet<string>(
            (keepImageIds ?? new List<string>()).Where(x => !string.IsNullOrWhiteSpace(x)),
            StringComparer.OrdinalIgnoreCase);

        var keptImages = product.Images
            .Where(x => keepSet.Contains(x.IdProductImage))
            .OrderBy(x => x.SortOrder)
            .ToList();

        var removedImages = product.Images
            .Where(x => !keepSet.Contains(x.IdProductImage))
            .ToList();

        var incomingFiles = newPhotos?.ToList() ?? new List<IFormFile>();
        var totalImages = keptImages.Count + incomingFiles.Count;
        if (totalImages < MinPhotos || totalImages > MaxPhotos)
        {
            throw new ValidationException("Jumlah foto produk harus minimal 1 dan maksimal 10.");
        }

        foreach (var file in incomingFiles)
        {
            if (file.Length == 0 || !FileStorageService.IsAllowedImage(file))
            {
                throw new ValidationException("Format foto harus .jpg, .jpeg, atau .png.");
            }
        }

        var now = DateTime.UtcNow;
        var newlySavedUrls = new List<string>();
        var addedEntities = new List<ProductImage>();

        try
        {
            var sortOrder = 0;
            foreach (var img in keptImages)
            {
                img.SortOrder = sortOrder++;
            }

            foreach (var file in incomingFiles)
            {
                var url = await _storage.SaveProductImageAsync(file, cancellationToken);
                newlySavedUrls.Add(url);
                addedEntities.Add(new ProductImage
                {
                    IdProductImage = Guid.NewGuid().ToString(),
                    IdProduct = product.IdProduct,
                    ImageUrl = url,
                    SortOrder = sortOrder++,
                    Stsrc = true,
                    Datein = now,
                    Userin = currentUserId
                });
            }

            product.Name = cleanName;
            product.Price = parsedPrice;
            product.Description = cleanDescription;
            product.Dateup = now;
            product.Userup = currentUserId;

            if (removedImages.Count > 0)
            {
                _products.RemoveImages(removedImages);
            }

            if (addedEntities.Count > 0)
            {
                _products.AddImages(addedEntities);
            }

            await _products.SaveChangesAsync(cancellationToken);

            foreach (var removed in removedImages)
            {
                _storage.DeleteUploadIfLocal(removed.ImageUrl);
            }

            return new UpdateProductResponse(product.IdProduct, product.Name);
        }
        catch
        {
            foreach (var url in newlySavedUrls)
            {
                _storage.DeleteUploadIfLocal(url);
            }
            throw;
        }
    }

    public async Task MarkAsSoldAsync(string idProduct, string currentUserId, CancellationToken cancellationToken)
    {
        var product = await _products.FindTrackedAsync(idProduct, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Produk tidak ditemukan.");
        }

        if (product.IdSeller != currentUserId)
        {
            throw new ForbiddenException("FORBIDDEN", "Anda tidak memiliki izin untuk memperbarui produk ini.");
        }

        if (!product.IsSold)
        {
            var now = DateTime.UtcNow;
            product.IsSold = true;
            product.SoldAt = now;
            product.Dateup = now;
            product.Userup = currentUserId;
            await _products.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task DeleteAsync(string idProduct, string currentUserId, CancellationToken cancellationToken)
    {
        var product = await _products.FindTrackedWithImagesAsync(idProduct, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Produk tidak ditemukan.");
        }

        if (product.IdSeller != currentUserId)
        {
            throw new ForbiddenException("FORBIDDEN", "Anda tidak memiliki izin untuk menghapus produk ini.");
        }

        var imageUrls = product.Images.Select(x => x.ImageUrl).ToList();
        await _products.DeleteCascadeSafeAsync(product, cancellationToken);

        foreach (var url in imageUrls)
        {
            _storage.DeleteUploadIfLocal(url);
        }
    }

    private static decimal ValidateProductFields(string cleanName, string? priceRaw, string cleanDescription)
    {
        if (string.IsNullOrWhiteSpace(cleanName))
        {
            throw new ValidationException("Nama item wajib diisi.");
        }

        if (cleanName.Length > 150)
        {
            throw new ValidationException("Nama item maksimal 150 karakter.");
        }

        var cleanPrice = (priceRaw ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(cleanPrice))
        {
            throw new ValidationException("Harga wajib diisi.");
        }

        if (!PureIntegerRegex().IsMatch(cleanPrice) ||
            !decimal.TryParse(cleanPrice, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedPrice) ||
            parsedPrice <= 0)
        {
            throw new ValidationException("Harga harus berupa angka murni lebih dari 0 tanpa titik atau koma.");
        }

        if (string.IsNullOrWhiteSpace(cleanDescription))
        {
            throw new ValidationException("Deskripsi wajib diisi.");
        }

        if (cleanDescription.Length > MaxDescriptionLength)
        {
            throw new ValidationException("Deskripsi maksimal 2000 karakter.");
        }

        return parsedPrice;
    }

    private static ProductCardDto MapCard(Product product)
    {
        var thumb = product.Images
            .OrderBy(x => x.SortOrder)
            .Select(x => x.ImageUrl)
            .FirstOrDefault() ?? string.Empty;

        return new ProductCardDto(
            product.IdProduct,
            product.Name,
            product.Price,
            thumb,
            product.IsSold,
            DateTime.SpecifyKind(product.Datein, DateTimeKind.Utc));
    }

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex PureIntegerRegex();
}
