using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [RequirePermission("MASTER_PRODUCT_VIEW")]
    public async Task<ActionResult<PagedResult<ProductListResponse>>> GetAll([FromQuery] ProductQueryParams queryParams)
    {
        var result = await _productService.GetAllAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [RequirePermission("MASTER_PRODUCT_VIEW")]
    public async Task<ActionResult<ProductDetailResponse>> GetById(long id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<ActionResult<ProductDetailResponse>> Create([FromBody] CreateProductRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var product = await _productService.CreateAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<ActionResult<ProductDetailResponse>> Update(long id, [FromBody] UpdateProductRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var product = await _productService.UpdateAsync(id, request, username);
            return Ok(product);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/lifecycle")]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<IActionResult> UpdateLifecycle(long id, [FromBody] UpdateProductLifecycleRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _productService.UpdateLifecycleStatusAsync(id, request.LifecycleStatus, username);

            if (!result)
                return NotFound();

            return Ok(new { message = "Lifecycle status updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<IActionResult> Delete(long id)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var result = await _productService.DeleteAsync(id, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "Product cancelled successfully" });
    }

    [HttpPost("{hontisProductCode}/change-prices")]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<ActionResult<ChangePricesResponse>> ChangePrices(string hontisProductCode, [FromBody] ChangePricesRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _productService.ChangePricesAsync(hontisProductCode, request, username);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{hontisProductCode}/price-history")]
    [RequirePermission("MASTER_PRODUCT_VIEW")]
    public async Task<ActionResult<List<PriceHistoryResponse>>> GetPriceHistory(string hontisProductCode)
    {
        var result = await _productService.GetPriceHistoryAsync(hontisProductCode);
        return Ok(result);
    }

    [HttpGet("{hontisProductCode}/current-prices")]
    [RequirePermission("MASTER_PRODUCT_VIEW")]
    public async Task<ActionResult<CurrentPricesResponse>> GetCurrentPrices(string hontisProductCode)
    {
        var result = await _productService.GetCurrentPricesAsync(hontisProductCode);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}

