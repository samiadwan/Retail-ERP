using Microsoft.AspNetCore.Mvc;
using RetailPOS.API.Models.DTOs;
using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController(ISaleService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleDto dto)
    {
        if (dto.ProductId == Guid.Empty)
            return BadRequest(new { error = "A valid productId is required." });

        try
        {
            var sale = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = sale.Id }, sale);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
