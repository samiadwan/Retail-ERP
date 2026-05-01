using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Services;

public sealed class NoOpCentralDatabaseGuard : ICentralDatabaseGuard
{
    public Task EnsureCentralWritableAsync(CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
