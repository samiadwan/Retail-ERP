using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RetailPOS.API.Data;
using RetailPOS.API.Repositories;
using RetailPOS.API.Repositories.Interfaces;
using RetailPOS.API.Services;
using RetailPOS.API.Services.Interfaces;
using RetailPOS.API.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LocalDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("LocalSqlite")));

builder.Services.AddDbContext<CentralDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("CentralSqlite")));

builder.Services.AddSingleton<ICentralDatabaseGuard, NoOpCentralDatabaseGuard>();

builder.Services.Configure<SyncWorkerOptions>(
    builder.Configuration.GetSection(SyncWorkerOptions.SectionName));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<ISyncService, SyncService>();

builder.Services.AddHostedService<SyncBackgroundWorker>();

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy
                .SetIsOriginAllowed(origin =>
                {
                    if (string.IsNullOrWhiteSpace(origin))
                    {
                        return false;
                    }
                    try
                    {
                        var uri = new Uri(origin);
                        return uri.Host is "localhost" or "127.0.0.1";
                    }
                    catch (UriFormatException)
                    {
                        return false;
                    }
                })
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
        else
        {
            policy.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var localDb = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
    var centralDb = scope.ServiceProvider.GetRequiredService<CentralDbContext>();
    await localDb.Database.EnsureCreatedAsync();
    await centralDb.Database.EnsureCreatedAsync();

    if (app.Configuration.GetValue("DemoSeed:Enabled", false))
    {
        await DevDataSeeder.SeedSampleProductsIfEmptyAsync(localDb);
    }
}

app.UseCors("Angular");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.MapPost("/sync-sales", async (ISyncService sync) =>
{
    var (synced, failed) = await sync.SyncPendingAsync();
    return Results.Ok(new
    {
        message = $"Sync complete. Synced: {synced}, Failed: {failed}",
        synced,
        failed
    });
});

app.MapGet("/", () => Results.Ok(new { service = "RetailPOS.API", status = "ok" }));

app.Run();

/// <summary>Exposes <see cref="Program"/> to <see cref="Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory{TEntryPoint}"/>.</summary>
public partial class Program;