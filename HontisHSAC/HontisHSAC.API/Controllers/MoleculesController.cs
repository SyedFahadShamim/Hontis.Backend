using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MoleculesController : ControllerBase
{
    private readonly IProductService _productService;

    public MoleculesController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<MoleculeListResponse>>> GetAll()
    {
        var result = await _productService.GetMoleculesAsync();
        return Ok(result);
    }
}


