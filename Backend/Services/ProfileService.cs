using System.Text.RegularExpressions;
using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BinusMarketplace.Api.Services;

public partial class ProfileService
{
    private const long MaxAvatarBytes = 2 * 1024 * 1024;

    private readonly UserRepository _users;
    private readonly FileStorageService _storage;
    private readonly PasswordHasher<User> _hasher = new();

    public ProfileService(UserRepository users, FileStorageService storage)
    {
        _users = users;
        _storage = storage;
    }

    public async Task<ProfileResponse> GetProfileAsync(string currentUserId, CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdAsync(currentUserId, cancellationToken)
            ?? throw new NotFoundException("Pengguna tidak ditemukan.");

        return MapProfile(user);
    }

    public async Task<ProfileResponse> UpdateProfileAsync(
        string currentUserId,
        string? firstName,
        string? lastName,
        string? phoneNumber,
        string? address,
        IFormFile? photo,
        CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdAsync(currentUserId, cancellationToken)
            ?? throw new NotFoundException("Pengguna tidak ditemukan.");

        var cleanFirst = (firstName ?? string.Empty).Trim();
        var cleanLast = (lastName ?? string.Empty).Trim();
        var cleanPhone = (phoneNumber ?? string.Empty).Trim();
        var cleanAddress = (address ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(cleanFirst) ||
            string.IsNullOrWhiteSpace(cleanPhone) ||
            string.IsNullOrWhiteSpace(cleanAddress))
        {
            throw new ValidationException("First Name, Phone Number, dan Address wajib diisi.");
        }

        if (!DigitsRegex().IsMatch(cleanPhone))
        {
            throw new ValidationException("Phone Number wajib berupa angka murni.");
        }

        string? newAvatarUrl = null;
        var oldAvatarUrl = user.AvatarUrl;

        if (photo is not null && photo.Length > 0)
        {
            if (photo.Length > MaxAvatarBytes)
            {
                throw new ValidationException("Ukuran foto profil maksimal 2MB.");
            }

            if (!FileStorageService.IsAllowedImage(photo))
            {
                throw new ValidationException("Format foto profil harus JPG atau PNG.");
            }

            newAvatarUrl = await _storage.SaveAvatarImageAsync(photo, cancellationToken);
        }

        try
        {
            user.FirstName = cleanFirst;
            user.LastName = cleanLast;
            user.PhoneNumber = cleanPhone;
            user.Address = cleanAddress;
            if (newAvatarUrl is not null)
            {
                user.AvatarUrl = newAvatarUrl;
            }
            user.Dateup = DateTime.UtcNow;
            user.Userup = currentUserId;

            await _users.SaveChangesAsync(cancellationToken);

            if (newAvatarUrl is not null && !string.IsNullOrWhiteSpace(oldAvatarUrl))
            {
                _storage.DeleteUploadIfLocal(oldAvatarUrl);
            }

            return MapProfile(user);
        }
        catch
        {
            if (newAvatarUrl is not null)
            {
                _storage.DeleteUploadIfLocal(newAvatarUrl);
            }
            throw;
        }
    }

    public async Task ChangePasswordAsync(
        string currentUserId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdAsync(currentUserId, cancellationToken)
            ?? throw new NotFoundException("Pengguna tidak ditemukan.");

        var current = request.CurrentPassword ?? string.Empty;
        var next = request.NewPassword ?? string.Empty;
        var confirm = request.ConfirmNewPassword ?? string.Empty;

        if (string.IsNullOrWhiteSpace(current) ||
            string.IsNullOrWhiteSpace(next) ||
            string.IsNullOrWhiteSpace(confirm))
        {
            throw new ValidationException("Semua kolom kata sandi wajib diisi.");
        }

        if (next != confirm)
        {
            throw new ValidationException("Sandi baru tidak cocok");
        }

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, current);
        if (verify == PasswordVerificationResult.Failed)
        {
            throw new ValidationException("Sandi saat ini salah.");
        }

        user.PasswordHash = _hasher.HashPassword(user, next);
        user.Dateup = DateTime.UtcNow;
        user.Userup = currentUserId;
        await _users.SaveChangesAsync(cancellationToken);
    }

    private static ProfileResponse MapProfile(User user)
    {
        return new ProfileResponse(
            user.IdUser,
            user.Username,
            user.FirstName,
            user.LastName,
            user.BirthDate.ToString("yyyy-MM-dd"),
            user.Gender,
            user.PhoneNumber,
            user.Address,
            user.AvatarUrl,
            user.LastLoginAt.HasValue
                ? DateTime.SpecifyKind(user.LastLoginAt.Value, DateTimeKind.Utc)
                : null);
    }

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex DigitsRegex();
}
