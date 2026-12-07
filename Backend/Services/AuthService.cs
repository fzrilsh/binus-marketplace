using System.Globalization;
using System.Text.RegularExpressions;
using BinusMarketplace.Api.Data.Entities;
using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Repositories;
using BinusMarketplace.Api.Security;
using Microsoft.AspNetCore.Identity;

namespace BinusMarketplace.Api.Services;

public partial class AuthService
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly UserRepository _users;
    private readonly JwtTokenService _tokens;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(UserRepository users, JwtTokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var username = (request.Username ?? string.Empty).Trim();
        var firstName = (request.FirstName ?? string.Empty).Trim();
        var lastName = (request.LastName ?? string.Empty).Trim();
        var gender = (request.Gender ?? string.Empty).Trim();
        var phone = (request.PhoneNumber ?? string.Empty).Trim();
        var address = (request.Address ?? string.Empty).Trim();
        var birthDateRaw = (request.BirthDate ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(birthDateRaw) ||
            string.IsNullOrWhiteSpace(gender) ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(address))
        {
            throw new ValidationException("Semua field wajib diisi.");
        }

        if (request.ConfirmPassword is not null && password != request.ConfirmPassword)
        {
            throw new ValidationException("Kata sandi tidak cocok");
        }

        if (gender != "Male" && gender != "Female")
        {
            throw new ValidationException("Gender tidak valid.");
        }

        if (!DigitsRegex().IsMatch(phone))
        {
            throw new ValidationException("Nomor telepon hanya boleh berisi angka.");
        }

        if (!TryParseBirthDate(birthDateRaw, out var birthDate))
        {
            throw new ValidationException("Format tanggal lahir tidak valid.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (birthDate > today)
        {
            throw new ValidationException("Tanggal lahir tidak boleh di masa depan.");
        }

        if (birthDate > today.AddYears(-13))
        {
            throw new ValidationException("Usia minimal untuk mendaftar adalah 13 tahun.");
        }

        if (await _users.UsernameExistsAsync(username, cancellationToken))
        {
            throw new ConflictException("USERNAME_EXISTS", "Username telah digunakan, silakan pilih yang lain");
        }

        var now = DateTime.UtcNow;
        var user = new User
        {
            IdUser = Guid.NewGuid().ToString(),
            Username = username,
            FirstName = firstName,
            LastName = lastName,
            BirthDate = birthDate,
            Gender = gender,
            PhoneNumber = phone,
            Address = address,
            AvatarUrl = null,
            LastLoginAt = null,
            FailedLoginAttempts = 0,
            LockoutEndAt = null,
            Stsrc = true,
            Datein = now,
            Userin = "SYSTEM"
        };
        user.PasswordHash = _hasher.HashPassword(user, password);

        await _users.AddAsync(user, cancellationToken);

        return new RegisterResponse(user.IdUser, user.Username);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var username = (request.Username ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationException("Username dan password wajib diisi.");
        }

        var user = await _users.FindByUsernameAsync(username, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException("INVALID_LOGIN", "Username atau password salah");
        }

        var now = DateTime.UtcNow;
        if (user.LockoutEndAt.HasValue && user.LockoutEndAt.Value > now)
        {
            throw new TooManyRequestsException("TOO_MANY_REQUESTS", "Terlalu banyak percobaan, coba lagi nanti");
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            user.FailedLoginAttempts += 1;
            if (user.FailedLoginAttempts >= MaxFailedAttempts)
            {
                user.LockoutEndAt = now.Add(LockoutDuration);
                await _users.SaveChangesAsync(cancellationToken);
                throw new TooManyRequestsException("TOO_MANY_REQUESTS", "Terlalu banyak percobaan, coba lagi nanti");
            }

            await _users.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedException("INVALID_LOGIN", "Username atau password salah");
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEndAt = null;
        user.LastLoginAt = now;
        user.Dateup = now;
        user.Userup = user.IdUser;
        await _users.SaveChangesAsync(cancellationToken);

        var token = _tokens.CreateToken(user);
        return new LoginResponse(
            token,
            new LoginUser(user.IdUser, user.Username, user.FirstName, user.LastName, user.AvatarUrl));
    }

    private static bool TryParseBirthDate(string raw, out DateOnly result)
    {
        string[] formats = ["yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy"];
        return DateOnly.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
    }

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex DigitsRegex();
}
