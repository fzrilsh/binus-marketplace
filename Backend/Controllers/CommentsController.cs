using BinusMarketplace.Api.Dtos;
using BinusMarketplace.Api.Security;
using BinusMarketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/products/{productId}/comments")]
public class CommentsController : ControllerBase
{
    private readonly CommentService _comments;

    public CommentsController(CommentService comments)
    {
        _comments = comments;
    }

    [HttpPost]
    public async Task<ActionResult<CommentDto>> Create(
        string productId,
        CreateCommentRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _comments.AddCommentAsync(productId, userId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }
}
