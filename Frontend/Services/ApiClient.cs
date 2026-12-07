using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BinusMarketplace.WebClient.Models;

namespace BinusMarketplace.WebClient.Services;

public class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public ApiClient(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        var baseUrl = configuration["Api:BaseUrl"] ?? "http://localhost:5283";
        _http.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        _http.Timeout = TimeSpan.FromSeconds(45);
    }

    public Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken) =>
        PostAsync<LoginRequest, LoginResponse>("api/v1/auth/login", request, null, cancellationToken);

    public Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken) =>
        PostAsync<RegisterRequest, RegisterResponse>("api/v1/auth/register", request, null, cancellationToken);

    public Task<PagedProductsResponse> GetMyListingsAsync(string? search, int page, int pageSize, string token, CancellationToken cancellationToken) =>
        GetAsync<PagedProductsResponse>(
            $"api/v1/products/my?search={Uri.EscapeDataString(search ?? string.Empty)}&page={page}&pageSize={pageSize}",
            token,
            cancellationToken);

    public Task<PagedProductsResponse> GetMarketplaceAsync(string? search, int page, int pageSize, string token, CancellationToken cancellationToken) =>
        GetAsync<PagedProductsResponse>(
            $"api/v1/products/marketplace?search={Uri.EscapeDataString(search ?? string.Empty)}&page={page}&pageSize={pageSize}",
            token,
            cancellationToken);

    public Task<ProductDetailResponse> GetProductDetailAsync(string id, string token, CancellationToken cancellationToken) =>
        GetAsync<ProductDetailResponse>($"api/v1/products/{Uri.EscapeDataString(id)}", token, cancellationToken);

    public Task<CreateProductResponse> CreateProductAsync(MultipartFormDataContent form, string token, CancellationToken cancellationToken) =>
        SendMultipartAsync<CreateProductResponse>(HttpMethod.Post, "api/v1/products", form, token, cancellationToken);

    public Task<UpdateProductResponse> UpdateProductAsync(string id, MultipartFormDataContent form, string token, CancellationToken cancellationToken) =>
        SendMultipartAsync<UpdateProductResponse>(HttpMethod.Put, $"api/v1/products/{Uri.EscapeDataString(id)}", form, token, cancellationToken);

    public Task<JsonElement> MarkProductSoldAsync(string id, string token, CancellationToken cancellationToken) =>
        SendEmptyAsync<JsonElement>(HttpMethod.Patch, $"api/v1/products/{Uri.EscapeDataString(id)}/sold", token, cancellationToken);

    public Task<JsonElement> DeleteProductAsync(string id, string token, CancellationToken cancellationToken) =>
        SendEmptyAsync<JsonElement>(HttpMethod.Delete, $"api/v1/products/{Uri.EscapeDataString(id)}", token, cancellationToken);

    public Task<CommentDto> PostCommentAsync(string idProduct, CreateCommentRequest request, string token, CancellationToken cancellationToken) =>
        PostAsync<CreateCommentRequest, CommentDto>($"api/v1/products/{Uri.EscapeDataString(idProduct)}/comments", request, token, cancellationToken);

    public Task<NotificationListResponse> GetNotificationsAsync(string token, CancellationToken cancellationToken) =>
        GetAsync<NotificationListResponse>("api/v1/notifications", token, cancellationToken);

    public Task<JsonElement> MarkNotificationReadAsync(string id, string token, CancellationToken cancellationToken) =>
        SendEmptyAsync<JsonElement>(HttpMethod.Patch, $"api/v1/notifications/{Uri.EscapeDataString(id)}/read", token, cancellationToken);

    public Task<ProfileResponse> GetProfileAsync(string token, CancellationToken cancellationToken) =>
        GetAsync<ProfileResponse>("api/v1/profile", token, cancellationToken);

    public Task<ProfileResponse> UpdateProfileAsync(MultipartFormDataContent form, string token, CancellationToken cancellationToken) =>
        SendMultipartAsync<ProfileResponse>(HttpMethod.Put, "api/v1/profile", form, token, cancellationToken);

    public Task<JsonElement> ChangePasswordAsync(ChangePasswordRequest request, string token, CancellationToken cancellationToken) =>
        SendJsonAsync<ChangePasswordRequest, JsonElement>(HttpMethod.Put, "api/v1/profile/password", request, token, cancellationToken);

    public async Task<(byte[] Bytes, string ContentType)?> GetMediaAsync(string path, CancellationToken cancellationToken)
    {
        var cleanPath = path.TrimStart('/');
        using var response = await _http.GetAsync($"uploads/{cleanPath}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
        return (bytes, contentType);
    }

    private async Task<TResponse> GetAsync<TResponse>(string url, string token, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        AddToken(request, token);
        using var response = await _http.SendAsync(request, cancellationToken);
        return await ReadAsync<TResponse>(response);
    }

    private Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest body, string? token, CancellationToken cancellationToken) =>
        SendJsonAsync<TRequest, TResponse>(HttpMethod.Post, url, body, token, cancellationToken);

    private async Task<TResponse> SendJsonAsync<TRequest, TResponse>(
        HttpMethod method,
        string url,
        TRequest body,
        string? token,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url)
        {
            Content = JsonContent.Create(body, options: JsonOptions)
        };
        AddToken(request, token);
        using var response = await _http.SendAsync(request, cancellationToken);
        return await ReadAsync<TResponse>(response);
    }

    private async Task<TResponse> SendEmptyAsync<TResponse>(
        HttpMethod method,
        string url,
        string token,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url);
        AddToken(request, token);
        using var response = await _http.SendAsync(request, cancellationToken);
        return await ReadAsync<TResponse>(response);
    }

    private async Task<TResponse> SendMultipartAsync<TResponse>(
        HttpMethod method,
        string url,
        MultipartFormDataContent form,
        string token,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url)
        {
            Content = form
        };
        AddToken(request, token);
        using var response = await _http.SendAsync(request, cancellationToken);
        return await ReadAsync<TResponse>(response);
    }

    private static void AddToken(HttpRequestMessage request, string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static async Task<TResponse> ReadAsync<TResponse>(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadAsStringAsync();
        if (response.IsSuccessStatusCode)
        {
            var success = JsonSerializer.Deserialize<TResponse>(payload, JsonOptions);
            return success!;
        }

        var code = "INTERNAL_ERROR";
        var message = "Terjadi kesalahan pada server.";
        try
        {
            using var doc = JsonDocument.Parse(payload);
            if (doc.RootElement.TryGetProperty("code", out var codeElement))
            {
                code = codeElement.GetString() ?? code;
            }
            if (doc.RootElement.TryGetProperty("message", out var messageElement))
            {
                message = messageElement.GetString() ?? message;
            }
        }
        catch (JsonException)
        {
        }

        throw new ApiException(code, message, (int)response.StatusCode);
    }
}
