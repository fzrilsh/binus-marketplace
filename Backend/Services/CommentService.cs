using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Repositories;

namespace BinusMarketplace.Api.Services;

public class CommentService
{
    private const int MaxCommentLength = 500;

    private readonly ProductRepository _products;
    private readonly CommentRepository _comments;

    public CommentService(ProductRepository products, CommentRepository comments)
    {
        _products = products;
        _comments = comments;
    }

    public async Task<CommentDto> AddCommentAsync(
        string idProduct,
        string currentUserId,
        CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        var message = (request.Message ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ValidationException("Komentar tidak boleh kosong");
        }

        if (message.Length > MaxCommentLength)
        {
            throw new ValidationException("Komentar maksimal 500 karakter.");
        }

        var product = await _products.FindTrackedAsync(idProduct, cancellationToken);
        if (product is null)
        {
            throw new NotFoundException("Produk tidak ditemukan.");
        }

        var isSeller = product.IdSeller == currentUserId;
        if (product.IsSold && !isSeller)
        {
            throw new NotFoundException("Produk sudah terjual.");
        }

        var author = await _comments.FindUserByIdAsync(currentUserId, cancellationToken)
            ?? throw new UnauthorizedException("UNAUTHORIZED", "Pengguna tidak ditemukan.");

        var now = DateTime.UtcNow;
        var comment = new Comment
        {
            IdComment = Guid.NewGuid().ToString(),
            IdProduct = product.IdProduct,
            IdUser = currentUserId,
            Message = message,
            Stsrc = true,
            Datein = now,
            Userin = currentUserId
        };

        Notification? notification = null;
        if (!isSeller)
        {
            var preview = message.Length > 200 ? message[..200] : message;
            notification = new Notification
            {
                IdNotification = Guid.NewGuid().ToString(),
                IdRecipient = product.IdSeller,
                IdSender = currentUserId,
                IdProduct = product.IdProduct,
                IdComment = comment.IdComment,
                MessagePreview = preview,
                IsRead = false,
                Stsrc = true,
                Datein = now,
                Userin = currentUserId
            };
        }

        await _comments.AddCommentWithOptionalNotificationAsync(comment, notification, cancellationToken);

        return new CommentDto(
            comment.IdComment,
            author.IdUser,
            $"{author.FirstName} {author.LastName}".Trim(),
            isSeller,
            comment.Message,
            DateTime.SpecifyKind(comment.Datein, DateTimeKind.Utc));
    }
}
