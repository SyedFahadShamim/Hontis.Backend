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
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    [RequirePermission("MASTER_SUPPLIER_VIEW")]
    public async Task<ActionResult<PagedResult<SupplierListResponse>>> GetAll([FromQuery] ProductCategoryQueryParams queryParams)
    {
        var result = await _supplierService.GetAllAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [RequirePermission("MASTER_SUPPLIER_VIEW")]
    public async Task<ActionResult<SupplierDetailResponse>> GetById(long id)
    {
        var supplier = await _supplierService.GetByIdAsync(id);

        if (supplier == null)
            return NotFound();

        return Ok(supplier);
    }

    [HttpPost]
    [RequirePermission("MASTER_SUPPLIER_EDIT")]
    public async Task<ActionResult<SupplierDetailResponse>> Create([FromBody] CreateSupplierRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var supplier = await _supplierService.CreateAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = supplier.SupplierId }, supplier);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("MASTER_SUPPLIER_EDIT")]
    public async Task<ActionResult<SupplierDetailResponse>> Update(long id, [FromBody] UpdateSupplierRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var supplier = await _supplierService.UpdateAsync(id, request, username);
            return Ok(supplier);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [RequirePermission("MASTER_SUPPLIER_EDIT")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _supplierService.UpdateStatusAsync(id, request.Status, username);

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
    [RequirePermission("MASTER_SUPPLIER_EDIT")]
    public async Task<IActionResult> Delete(long id)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var result = await _supplierService.DeleteAsync(id, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "Supplier deleted successfully" });
    }
}
