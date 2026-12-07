namespace BinusMarketplace.Api.Dtos;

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
