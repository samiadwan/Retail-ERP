using System.ComponentModel.DataAnnotations;

namespace RetailPOS.API.Models.DTOs;

/// <summary>
/// Request body for <c>POST /api/sales</c>.
/// <paramref name="Barcode"/> simulates a scanner read; it is not currently used by the
/// server (we look up the product by <paramref name="ProductId"/>) but is carried through
/// so the snapshot in <see cref="Sale.Barcode"/> matches exactly what the cashier saw.
/// </summary>
public record CreateSaleDto(
    Guid ProductId,
    [param: Range(1, int.MaxValue)]
    int Quantity,
    [param: Required]
    [param: MaxLength(64)]
    string Barcode
);
