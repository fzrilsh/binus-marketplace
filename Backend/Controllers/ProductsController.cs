using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Security;
using BinusMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _products;

    public ProductsController(ProductService products)
    {
        _products = products;
    }

    [HttpGet("my")]
    public async Task<ActionResult<PagedProductsResponse>> GetMyListings(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 4,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _products.GetMyListingsAsync(userId, search, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("marketplace")]
    public async Task<ActionResult<PagedProductsResponse>> GetMarketplace(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 4,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _products.GetMarketplaceAsync(userId, search, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDetailResponse>> GetDetail(
        string id,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _products.GetDetailAsync(id, userId, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<ActionResult<CreateProductResponse>> Create(
        [FromForm] string? name,
        [FromForm] string? price,
        [FromForm] string? description,
        [FromForm] IFormFileCollection? photos,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _products.CreateAsync(userId, name, price, description, photos, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("{id}")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<ActionResult<UpdateProductResponse>> Update(
        string id,
        [FromForm] string? name,
        [FromForm] string? price,
        [FromForm] string? description,
        [FromForm] List<string>? keepImageIds,
        [FromForm] IFormFileCollection? newPhotos,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _products.UpdateAsync(id, userId, name, price, description, keepImageIds, newPhotos, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id}/sold")]
    public async Task<IActionResult> MarkAsSold(
        string id,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        await _products.MarkAsSoldAsync(id, userId, cancellationToken);
        return Ok(new { message = "Produk berhasil ditandai terjual." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        string id,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        await _products.DeleteAsync(id, userId, cancellationToken);
        return Ok(new { message = "Produk berhasil dihapus." });
    }
}
