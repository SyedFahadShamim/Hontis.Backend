using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaxTypesController : ControllerBase
{
    private readonly IProductService _productService;

    public TaxTypesController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TaxTypeListResponse>>> GetAll()
    {
        var result = await _productService.GetTaxTypesAsync();
        return Ok(result);
    }
}


