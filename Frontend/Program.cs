using System.Net.Http.Headers;
using BinusMarketplace.WebClient.Models;
using BinusMarketplace.WebClient.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpClient<ApiClient>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/media/{**path}", async (string path, ApiClient api, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(path) || path.Contains(".."))
    {
        return Results.NotFound();
    }

    var media = await api.GetMediaAsync(path, cancellationToken);
    if (media is null)
    {
        return Results.NotFound();
    }

    return Results.File(media.Value.Bytes, media.Value.ContentType);
});

app.MapPost("/api/proxy/auth/login", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    try
    {
        var payload = await context.Request.ReadFromJsonAsync<LoginRequest>(cancellationToken: cancellationToken);
        if (payload is null)
        {
            return Results.BadRequest(new { code = "VALIDATION_ERROR", message = "Data login tidak valid." });
        }

        var result = await api.LoginAsync(payload, cancellationToken);
        SetAuthCookies(context.Response, result);
        return Results.Ok(result.User);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapPost("/api/proxy/auth/register", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    try
    {
        var payload = await context.Request.ReadFromJsonAsync<RegisterRequest>(cancellationToken: cancellationToken);
        if (payload is null)
        {
            return Results.BadRequest(new { code = "VALIDATION_ERROR", message = "Data registrasi tidak valid." });
        }

        var result = await api.RegisterAsync(payload, cancellationToken);
        return Results.Json(result, statusCode: StatusCodes.Status201Created);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapGet("/api/proxy/products/my", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var search = context.Request.Query["search"].ToString();
        var page = int.TryParse(context.Request.Query["page"], out var p) ? p : 1;
        var pageSize = int.TryParse(context.Request.Query["pageSize"], out var ps) ? ps : 4;
        var result = await api.GetMyListingsAsync(search, page, pageSize, token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapGet("/api/proxy/products/marketplace", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var search = context.Request.Query["search"].ToString();
        var page = int.TryParse(context.Request.Query["page"], out var p) ? p : 1;
        var pageSize = int.TryParse(context.Request.Query["pageSize"], out var ps) ? ps : 4;
        var result = await api.GetMarketplaceAsync(search, page, pageSize, token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapGet("/api/proxy/products/{id}", async (string id, HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var result = await api.GetProductDetailAsync(id, token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapPost("/api/proxy/products", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var form = await context.Request.ReadFormAsync(cancellationToken);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new StringContent(form["name"].ToString()), "name");
        multipart.Add(new StringContent(form["price"].ToString()), "price");
        multipart.Add(new StringContent(form["description"].ToString()), "description");

        var openedStreams = new List<Stream>();
        try
        {
            foreach (var file in form.Files)
            {
                var stream = file.OpenReadStream();
                openedStreams.Add(stream);
                var content = new StreamContent(stream);
                if (!string.IsNullOrWhiteSpace(file.ContentType))
                {
                    content.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                }
                multipart.Add(content, "photos", file.FileName);
            }

            var result = await api.CreateProductAsync(multipart, token, cancellationToken);
            return Results.Json(result, statusCode: StatusCodes.Status201Created);
        }
        finally
        {
            foreach (var stream in openedStreams)
            {
                await stream.DisposeAsync();
            }
        }
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
    catch (Exception ex) when (ex is TaskCanceledException || ex is HttpRequestException)
    {
        return Results.Json(
            new { code = "REQUEST_TIMEOUT", message = "Koneksi terputus saat mengunggah, silakan coba lagi" },
            statusCode: StatusCodes.Status504GatewayTimeout);
    }
});

app.MapPut("/api/proxy/products/{id}", async (string id, HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var form = await context.Request.ReadFormAsync(cancellationToken);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new StringContent(form["name"].ToString()), "name");
        multipart.Add(new StringContent(form["price"].ToString()), "price");
        multipart.Add(new StringContent(form["description"].ToString()), "description");

        foreach (var keepId in form["keepImageIds"])
        {
            if (!string.IsNullOrWhiteSpace(keepId))
            {
                multipart.Add(new StringContent(keepId), "keepImageIds");
            }
        }

        var openedStreams = new List<Stream>();
        try
        {
            foreach (var file in form.Files)
            {
                var stream = file.OpenReadStream();
                openedStreams.Add(stream);
                var content = new StreamContent(stream);
                if (!string.IsNullOrWhiteSpace(file.ContentType))
                {
                    content.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                }
                multipart.Add(content, "newPhotos", file.FileName);
            }

            var result = await api.UpdateProductAsync(id, multipart, token, cancellationToken);
            return Results.Ok(result);
        }
        finally
        {
            foreach (var stream in openedStreams)
            {
                await stream.DisposeAsync();
            }
        }
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
    catch (Exception ex) when (ex is TaskCanceledException || ex is HttpRequestException)
    {
        return Results.Json(
            new { code = "REQUEST_TIMEOUT", message = "Koneksi terputus saat mengunggah, silakan coba lagi" },
            statusCode: StatusCodes.Status504GatewayTimeout);
    }
});

app.MapPatch("/api/proxy/products/{id}/sold", async (string id, HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var result = await api.MarkProductSoldAsync(id, token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapDelete("/api/proxy/products/{id}", async (string id, HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var result = await api.DeleteProductAsync(id, token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapPost("/api/proxy/products/{id}/comments", async (string id, HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var payload = await context.Request.ReadFromJsonAsync<CreateCommentRequest>(cancellationToken: cancellationToken);
        if (payload is null)
        {
            return Results.BadRequest(new { code = "VALIDATION_ERROR", message = "Komentar tidak boleh kosong" });
        }

        var result = await api.PostCommentAsync(id, payload, token, cancellationToken);
        return Results.Json(result, statusCode: StatusCodes.Status201Created);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapGet("/api/proxy/notifications", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var result = await api.GetNotificationsAsync(token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapPatch("/api/proxy/notifications/{id}/read", async (string id, HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var result = await api.MarkNotificationReadAsync(id, token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapGet("/api/proxy/profile", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var result = await api.GetProfileAsync(token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapPut("/api/proxy/profile", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var form = await context.Request.ReadFormAsync(cancellationToken);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new StringContent(form["firstName"].ToString()), "firstName");
        multipart.Add(new StringContent(form["lastName"].ToString()), "lastName");
        multipart.Add(new StringContent(form["phoneNumber"].ToString()), "phoneNumber");
        multipart.Add(new StringContent(form["address"].ToString()), "address");

        Stream? openedStream = null;
        try
        {
            var photo = form.Files.GetFile("photo");
            if (photo is not null && photo.Length > 0)
            {
                openedStream = photo.OpenReadStream();
                var content = new StreamContent(openedStream);
                if (!string.IsNullOrWhiteSpace(photo.ContentType))
                {
                    content.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
                }
                multipart.Add(content, "photo", photo.FileName);
            }

            var result = await api.UpdateProfileAsync(multipart, token, cancellationToken);
            UpdateProfileCookies(context.Response, result);
            return Results.Ok(result);
        }
        finally
        {
            if (openedStream is not null)
            {
                await openedStream.DisposeAsync();
            }
        }
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapPut("/api/proxy/profile/password", async (HttpContext context, ApiClient api, CancellationToken cancellationToken) =>
{
    var token = context.Request.Cookies[SessionCookie.Name];
    if (string.IsNullOrEmpty(token))
    {
        return Results.Unauthorized();
    }

    try
    {
        var payload = await context.Request.ReadFromJsonAsync<ChangePasswordRequest>(cancellationToken: cancellationToken);
        if (payload is null)
        {
            return Results.BadRequest(new { code = "VALIDATION_ERROR", message = "Data kata sandi tidak valid." });
        }

        var result = await api.ChangePasswordAsync(payload, token, cancellationToken);
        return Results.Ok(result);
    }
    catch (ApiException ex)
    {
        return ApiFailure(ex);
    }
});

app.MapRazorPages();

app.Run();

static void SetAuthCookies(HttpResponse response, LoginResponse result)
{
    var cookieOpts = new CookieOptions
    {
        HttpOnly = true,
        Secure = false,
        SameSite = SameSiteMode.Lax,
        Expires = DateTimeOffset.UtcNow.AddHours(8)
    };
    var publicOpts = new CookieOptions
    {
        HttpOnly = false,
        Secure = false,
        SameSite = SameSiteMode.Lax,
        Expires = DateTimeOffset.UtcNow.AddHours(8)
    };

    response.Cookies.Append(SessionCookie.Name, result.Token, cookieOpts);
    response.Cookies.Append(SessionCookie.UserIdName, result.User.IdUser, publicOpts);
    response.Cookies.Append(SessionCookie.UsernameName, result.User.Username, publicOpts);
    response.Cookies.Append(SessionCookie.FullNameName, $"{result.User.FirstName} {result.User.LastName}".Trim(), publicOpts);
    response.Cookies.Append(SessionCookie.AvatarName, result.User.AvatarUrl ?? string.Empty, publicOpts);
}

static void UpdateProfileCookies(HttpResponse response, ProfileResponse profile)
{
    var publicOpts = new CookieOptions
    {
        HttpOnly = false,
        Secure = false,
        SameSite = SameSiteMode.Lax,
        Expires = DateTimeOffset.UtcNow.AddHours(8)
    };

    response.Cookies.Append(SessionCookie.FullNameName, $"{profile.FirstName} {profile.LastName}".Trim(), publicOpts);
    response.Cookies.Append(SessionCookie.AvatarName, profile.AvatarUrl ?? string.Empty, publicOpts);
}

static IResult ApiFailure(ApiException ex)
{
    return Results.Json(new { code = ex.Code, message = ex.Message }, statusCode: ex.StatusCode);
}
