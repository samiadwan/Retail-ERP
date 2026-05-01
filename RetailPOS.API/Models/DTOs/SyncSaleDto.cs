namespace RetailPOS.API.Models.DTOs;

/// <summary>
/// Wire payload for the central-ERP sync endpoint.
/// <para>
/// <see cref="Id"/> is carried over from the local <c>Sale.Id</c> and is the idempotency
/// key used by the central server to dedup on re-sends.
/// </para>
/// </summary>
public record SyncSaleDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string Barcode,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    DateTime Timestamp
);
