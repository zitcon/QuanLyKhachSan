#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.Extensions.Caching.Memory;
using QuanLyKhachSan.Core.Providers;
using Vinahelp.Common.Configuration;
using Vinahelp.NetCore.Logs;

var builder = WebApplication.CreateBuilder(args);

// ─── Logging ──────────────────────────────────────────────────────────────────
builder.Services.AddLogging();

// ─── Controllers + JSON ───────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateFormatString = "yyyy-MM-dd'T'HH:mm:ss";
    });

// ─── Memory Cache ─────────────────────────────────────────────────────────────
builder.Services.AddMemoryCache();

// ─── Vinahelp.Common: WriteLog ────────────────────────────────────────────────
builder.Services.AddSingleton<WriteLog>(sp =>
{
    var config = new LogCoreConfig
    {
        UseMail    = false,
        UseSlack   = false,
        UseDiscord = false,
    };
    return new WriteLog(config);
});

// ─── Vinahelp.Common.Configuration.IAppBaseConfiguration ─────────────────────
builder.Services.AddSingleton<IAppBaseConfiguration>(sp =>
{
    string connectionString = builder.Configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("Connection string 'Default' is not configured in appsettings.json.");

    return new AppBaseConfiguration(connectionString);
});

// ─── ProviderFactory (Singleton) ──────────────────────────────────────────────
// ProviderFactory là điểm trung tâm kết nối với Core.Providers (LLBLGen ORM)
builder.Services.AddSingleton<ProviderFactory>(sp =>
{
    var config      = sp.GetRequiredService<IAppBaseConfiguration>();
    var memoryCache = sp.GetRequiredService<IMemoryCache>() as MemoryCache
                      ?? new MemoryCache(new MemoryCacheOptions());
    var log         = sp.GetRequiredService<WriteLog>();

    return new ProviderFactory(config, memoryCache, log);
});

// ─── CORS (cho Blazor WASM dev) ───────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ─── Swagger (tuỳ chọn, hữu ích để test API) ─────────────────────────────────
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// ─── Middleware Pipeline ───────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.UseCors();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();
app.MapControllers();

// Fallback: Trả về index.html cho tất cả route không phải API (SPA routing)
app.MapFallbackToFile("index.html");

app.Run();
