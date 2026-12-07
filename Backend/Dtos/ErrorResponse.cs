namespace BinusMarketplace.Api.Dtos;

public record ErrorResponse(string Code, string Message, Dictionary<string, string>? Errors);
