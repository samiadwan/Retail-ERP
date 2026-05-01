namespace RetailPOS.API.Models;

/// <summary>
/// A single POS transaction recorded on the local outlet.
/// The <see cref="Id"/> doubles as the idempotency key when pushed to the central ERP
/// (see <see cref="SyncedSale"/>), so it must be generated once and reused on every retry.
/// <para>
/// Product name, barcode, and unit price are snapshotted at sale time so the record
/// remains correct even if the product is later renamed, rebarcoded, or repriced.
/// </para>
/// </summary>
public class Sale
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Barcode { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public SyncStatus SyncStatus { get; set; } = SyncStatus.Pending;

    public int SyncAttempts { get; set; } = 0;

    public DateTime? LastSyncAttemptAt { get; set; }

    public Product? Product { get; set; }
}
