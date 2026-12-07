using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories;

public class ProductRepository
{
    private readonly BinusMarketplaceDbContext _db;

    public ProductRepository(BinusMarketplaceDbContext db)
    {
        _db = db;
    }

    public async Task<(int TotalItems, List<Product> Items)> GetPagedMyListingsAsync(
        string sellerId,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.Products
            .AsNoTracking()
            .Include(x => x.Images)
            .Where(x => x.Stsrc && x.IdSeller == sellerId);

        var trimmed = (search ?? string.Empty).Trim();
        var hasSearch = !string.IsNullOrWhiteSpace(trimmed);

        if (hasSearch)
        {
            query = query.Where(x => x.Name.Contains(trimmed) || x.Description.Contains(trimmed));
        }

        query = query.OrderByDescending(x => x.Datein);

        if (!hasSearch)
        {
            var capped = await query.Take(30).ToListAsync(cancellationToken);
            var totalCapped = capped.Count;
            var paged = capped.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return (totalCapped, paged);
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (totalItems, items);
    }

    public async Task<(int TotalItems, List<Product> Items)> GetPagedMarketplaceAsync(
        string currentUserId,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.Products
            .AsNoTracking()
            .Include(x => x.Images)
            .Where(x => x.Stsrc && !x.IsSold && x.IdSeller != currentUserId);

        var trimmed = (search ?? string.Empty).Trim();
        var hasSearch = !string.IsNullOrWhiteSpace(trimmed);

        if (hasSearch)
        {
            query = query.Where(x => x.Name.Contains(trimmed) || x.Description.Contains(trimmed));
        }

        query = query.OrderByDescending(x => x.Datein);

        if (!hasSearch)
        {
            var capped = await query.Take(30).ToListAsync(cancellationToken);
            var totalCapped = capped.Count;
            var paged = capped.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return (totalCapped, paged);
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (totalItems, items);
    }

    public Task<Product?> FindDetailAsync(string idProduct, CancellationToken cancellationToken)
    {
        return _db.Products
            .AsNoTracking()
            .Include(x => x.Seller)
            .Include(x => x.Images.OrderBy(i => i.SortOrder))
            .Include(x => x.Comments.OrderBy(c => c.Datein))
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(x => x.IdProduct == idProduct && x.Stsrc, cancellationToken);
    }

    public Task<Product?> FindTrackedWithImagesAsync(string idProduct, CancellationToken cancellationToken)
    {
        return _db.Products
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.IdProduct == idProduct && x.Stsrc, cancellationToken);
    }

    public Task<Product?> FindTrackedAsync(string idProduct, CancellationToken cancellationToken)
    {
        return _db.Products
            .FirstOrDefaultAsync(x => x.IdProduct == idProduct && x.Stsrc, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }

    public void AddImages(IEnumerable<ProductImage> images)
    {
        _db.ProductImages.AddRange(images);
    }

    public void RemoveImages(IEnumerable<ProductImage> images)
    {
        _db.ProductImages.RemoveRange(images);
    }

    public async Task DeleteCascadeSafeAsync(Product product, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var notifications = await _db.Notifications
            .Where(x => x.IdProduct == product.IdProduct)
            .ToListAsync(cancellationToken);
        if (notifications.Count > 0)
        {
            _db.Notifications.RemoveRange(notifications);
        }

        var comments = await _db.Comments
            .Where(x => x.IdProduct == product.IdProduct)
            .ToListAsync(cancellationToken);
        if (comments.Count > 0)
        {
            _db.Comments.RemoveRange(comments);
        }

        var images = await _db.ProductImages
            .Where(x => x.IdProduct == product.IdProduct)
            .ToListAsync(cancellationToken);
        if (images.Count > 0)
        {
            _db.ProductImages.RemoveRange(images);
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
