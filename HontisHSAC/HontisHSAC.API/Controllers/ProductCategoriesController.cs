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
public class ProductCategoriesController : ControllerBase
{
    private readonly IProductCategoryService _productCategoryService;

    public ProductCategoriesController(IProductCategoryService productCategoryService)
    {
        _productCategoryService = productCategoryService;
    }

    [HttpGet]
    [RequirePermission("MASTER_PRODUCT_VIEW")]
    public async Task<ActionResult<PagedResult<ProductCategoryListResponse>>> GetAll([FromQuery] ProductCategoryQueryParams queryParams)
    {
        var result = await _productCategoryService.GetAllAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [RequirePermission("MASTER_PRODUCT_VIEW")]
    public async Task<ActionResult<ProductCategoryDetailResponse>> GetById(long id)
    {
        var category = await _productCategoryService.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        return Ok(category);
    }

    [HttpPost]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<ActionResult<ProductCategoryDetailResponse>> Create([FromBody] CreateProductCategoryRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var category = await _productCategoryService.CreateAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<ActionResult<ProductCategoryDetailResponse>> Update(long id, [FromBody] UpdateProductCategoryRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var category = await _productCategoryService.UpdateAsync(id, request, username);
            return Ok(category);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [RequirePermission("MASTER_PRODUCT_EDIT")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _productCategoryService.UpdateStatusAsync(id, request.Status, username);

            if (!result)
                return NotFound();

            return Ok(new { message = "Status updated successfully" });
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
        var result = await _productCategoryService.DeleteAsync(id, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "Category deleted successfully" });
    }
}
