using BinusMarketplace.Api.Features.Comments.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Features.Comments.Controllers;

[ApiController, Authorize, Route("api/v1/products/{productId:int}/comments")]
public class CommentsController(ICommentService comments) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CommentDto>>> Get(int productId) =>
        Ok(await comments.GetAsync(productId));

    [HttpPost]
    public async Task<ActionResult<CommentDto>> Add(int productId, CreateCommentRequest request) =>
        StatusCode(StatusCodes.Status201Created, await comments.AddAsync(productId, request));
}
