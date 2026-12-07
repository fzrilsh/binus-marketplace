namespace BinusMarketplace.Api.Dtos;

public record RegisterRequest(
    string Username,
    string FirstName,
    string LastName,
    string Password,
    string? ConfirmPassword,
    string BirthDate,
    string Gender,
    string PhoneNumber,
    string Address);

public record RegisterResponse(string IdUser, string Username);

public record LoginRequest(string Username, string Password);

public record LoginResponse(string Token, LoginUser User);

public record LoginUser(
    string IdUser,
    string Username,
    string FirstName,
    string LastName,
    string? AvatarUrl);
