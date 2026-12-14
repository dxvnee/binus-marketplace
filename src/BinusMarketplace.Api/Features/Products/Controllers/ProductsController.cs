using Asp.Versioning;
using BinusMarketplace.Api.Features.Products.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinusMarketplace.Api.Features.Products.Controllers;


[ApiVersion("1.0")]
[ApiController]
[Authorize]
[Route("api/v{v:apiVersion}/products")]
public class ProductsController(IProductService products) : ControllerBase
{
    [HttpGet("marketplace")]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> Marketplace([FromQuery] ProductQuery query) =>
        Ok(await products.GetMarketplaceAsync(query));

    [HttpGet("mine")]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> Mine([FromQuery] ProductQuery query) =>
        Ok(await products.GetMineAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDetailDto>> GetById(int id) =>
        Ok(await products.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateProductRequest request)
    {
        var id = await products.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateProductRequest request)
    {
        await products.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await products.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/sold")]
    public async Task<IActionResult> MarkAsSold(int id)
    {
        await products.MarkAsSoldAsync(id);
        return NoContent();
    }
}
