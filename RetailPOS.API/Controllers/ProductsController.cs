using Microsoft.AspNetCore.Mvc;
using RetailPOS.API.Models.DTOs;
using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var product = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
    }
}
