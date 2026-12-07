using BinusMarketplace.Api.Data;
using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BinusMarketplace.Api.Repositories;

public class UserRepository
{
    private readonly BinusMarketplaceDbContext _db;

    public UserRepository(BinusMarketplaceDbContext db)
    {
        _db = db;
    }

    public Task<User?> FindByIdAsync(string idUser, CancellationToken cancellationToken)
    {
        return _db.Users.FirstOrDefaultAsync(x => x.IdUser == idUser && x.Stsrc, cancellationToken);
    }

    public Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return _db.Users.FirstOrDefaultAsync(x => x.Username == username && x.Stsrc, cancellationToken);
    }

    public Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken)
    {
        return _db.Users.AnyAsync(x => x.Username == username, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
