namespace RetailPOS.API.Models;

/// <summary>
/// Tracks the sync state of a <see cref="Sale"/> against the central ERP.
/// Integer values are persisted in SQLite (see <c>LocalDbContext.OnModelCreating</c>).
/// </summary>
public enum SyncStatus
{
    Pending = 0,
    Synced = 1,
    Failed = 2,
}
