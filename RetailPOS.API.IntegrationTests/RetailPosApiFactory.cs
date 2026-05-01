using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using RetailPOS.API.Services.Interfaces;
using RetailPOS.API.Workers;

namespace RetailPOS.API.IntegrationTests;

public sealed class RetailPosApiFactoryOptions
{
    public string? LocalDbPath { get; set; }
    public string? CentralDbPath { get; set; }
    public ICentralDatabaseGuard? CentralGuard { get; set; }
    public bool RemoveHostedServices { get; set; } = true;
    public bool RetainDatabasesOnDispose { get; set; }
    public int? BackgroundSyncIntervalSeconds { get; set; }
}

public class RetailPosApiFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly RetailPosApiFactoryOptions _options;

    public string LocalDbPath { get; }
    public string CentralDbPath { get; }

    public RetailPosApiFactory(Action<RetailPosApiFactoryOptions>? configure = null)
    {
        _options = new RetailPosApiFactoryOptions();
        configure?.Invoke(_options);
        LocalDbPath = _options.LocalDbPath
            ?? Path.Combine(Path.GetTempPath(), $"retailpos-test-local-{Guid.NewGuid():N}.db");
        CentralDbPath = _options.CentralDbPath
            ?? Path.Combine(Path.GetTempPath(), $"retailpos-test-central-{Guid.NewGuid():N}.db");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:LocalSqlite", $"Data Source={LocalDbPath}");
        builder.UseSetting("ConnectionStrings:CentralSqlite", $"Data Source={CentralDbPath}");

        if (_options.BackgroundSyncIntervalSeconds is { } interval)
        {
            builder.UseSetting(
                $"{SyncWorkerOptions.SectionName}:IntervalSeconds",
                interval.ToString());
        }

        builder.UseSetting("DemoSeed:Enabled", "false");

        builder.ConfigureTestServices(services =>
        {
            if (_options.CentralGuard is { } guard)
            {
                services.RemoveAll(typeof(ICentralDatabaseGuard));
                services.AddSingleton<ICentralDatabaseGuard>(guard);
            }

            if (_options.RemoveHostedServices)
            {
                services.RemoveAll(typeof(IHostedService));
            }
        });
    }

    public new void Dispose()
    {
        base.Dispose();
        if (!_options.RetainDatabasesOnDispose)
        {
            TryDelete(LocalDbPath);
            TryDelete(CentralDbPath);
        }

        GC.SuppressFinalize(this);
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Best-effort cleanup.
        }
    }
}
