using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories;

public class CommentRepository
{
    private readonly BinusMarketplaceDbContext _db;

    public CommentRepository(BinusMarketplaceDbContext db)
    {
        _db = db;
    }

    public async Task AddCommentWithOptionalNotificationAsync(
        Comment comment,
        Notification? notification,
        CancellationToken cancellationToken)
    {
        _db.Comments.Add(comment);
        if (notification is not null)
        {
            _db.Notifications.Add(notification);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<User?> FindUserByIdAsync(string idUser, CancellationToken cancellationToken)
    {
        return _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.IdUser == idUser && x.Stsrc, cancellationToken);
    }
}
