namespace RetailPOS.API.Models;

/// <summary>
/// A <see cref="Sale"/> as it exists in the central ERP database after a successful sync.
/// The <see cref="Id"/> is carried over from the originating <see cref="Sale.Id"/> and
/// enforced unique at the DB level, so a re-push of the same sale is a no-op.
/// </summary>
public class SyncedSale
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Barcode { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime SaleTimestamp { get; set; }

    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
}
