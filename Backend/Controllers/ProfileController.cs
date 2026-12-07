using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Security;
using BinusMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/profile")]
public class ProfileController : ControllerBase
{
    private readonly ProfileService _profile;

    public ProfileController(ProfileService profile)
    {
        _profile = profile;
    }

    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> Get(CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _profile.GetProfileAsync(userId, cancellationToken);
        return Ok(result);
    }

    [HttpPut]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<ActionResult<ProfileResponse>> Update(
        [FromForm] string? firstName,
        [FromForm] string? lastName,
        [FromForm] string? phoneNumber,
        [FromForm] string? address,
        [FromForm] IFormFile? photo,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _profile.UpdateProfileAsync(userId, firstName, lastName, phoneNumber, address, photo, cancellationToken);
        return Ok(result);
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        await _profile.ChangePasswordAsync(userId, request, cancellationToken);
        return Ok(new { message = "Kata sandi berhasil diperbarui." });
    }
}
