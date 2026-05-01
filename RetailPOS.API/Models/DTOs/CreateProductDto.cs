using System.ComponentModel.DataAnnotations;

namespace RetailPOS.API.Models.DTOs;

/// <summary>
/// Request body for <c>POST /api/products</c>.
/// </summary>
public record CreateProductDto(
    [param: Required]
    [param: MaxLength(200)]
    string Name,
    [param: Required]
    [param: MaxLength(64)]
    string Barcode,
    [param: Range(0, 1_000_000_000)]
    decimal Price,
    [param: Range(0, int.MaxValue)]
    int StockQuantity
);
