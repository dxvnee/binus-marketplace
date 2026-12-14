using BinusMarketplace.Api.Features.Comments.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Features.Comments.Controllers;

[ApiController]
[Authorize]
[ApiVersion("1.0")]
[Route("api/v{v:apiVersion}/products/{productId:int}/comments")]
public class CommentsController(ICommentService comments) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> Get(int productId) =>
        Ok(await comments.GetAsync(productId));

    [HttpPost]
    public async Task<ActionResult<CommentDto>> Add(int productId, CreateCommentRequest request)
    {
        var created = await comments.AddAsync(productId, request);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}