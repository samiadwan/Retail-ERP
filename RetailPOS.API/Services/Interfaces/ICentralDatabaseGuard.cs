namespace RetailPOS.API.Services.Interfaces;

/// <summary>
/// Pre-flight check before writing to the simulated central SQLite DB.
/// Tests can substitute a guard that throws to mimic an unreachable central ERP.
/// </summary>
public interface ICentralDatabaseGuard
{
    Task EnsureCentralWritableAsync(CancellationToken cancellationToken = default);
}
