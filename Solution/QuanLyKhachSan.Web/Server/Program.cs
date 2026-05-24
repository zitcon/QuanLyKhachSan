#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.WebEncoders;
using QuanLyKhachSan.Server.Core.Builder;
using QuanLyKhachSan.Server.Core.Config;
using SD.LLBLGen.Pro.DQE.SqlServer;
using SD.LLBLGen.Pro.ORMSupportClasses;
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Vinahelp.NetCore.Logs;

var builder = WebApplication.CreateBuilder(args);

IConfiguration configuration = builder.Configuration;

// ─── Đọc cấu hình AppConfiguration từ appsettings.json ────────────────────────
AppKhachSanConfig appConfig = configuration
    .GetSection("AppConfiguration")
    .Get<AppKhachSanConfig>()
    ?? throw new InvalidOperationException("Thiếu section 'AppConfiguration' trong appsettings.json");

// ─── Khởi tạo WriteLog từ LogConfig trong AppConfiguration ────────────────────
WriteLog log = new WriteLog(appConfig.LogConfig);

// ─── Khởi tạo MemoryCache và AppBuilder ───────────────────────────────────────
MemoryCache memoryCache = new MemoryCache(new MemoryCacheOptions());
AppBuilder appBuilder   = new AppBuilder(appConfig, memoryCache, log);

// ─── Cấu hình LLBLGen kết nối SQL Server ──────────────────────────────────────
RuntimeConfiguration.ConfigureDQE<SQLServerDQEConfiguration>(p =>
    p.SetTraceLevel(TraceLevel.Verbose)
     .AddDbProviderFactory(typeof(Microsoft.Data.SqlClient.SqlClientFactory))
     .SetDefaultCompatibilityLevel(SqlServerCompatibilityLevel.SqlServer2012));

try
{
    RuntimeConfiguration.AddConnectionString(
        "ConnectionStringKhachSan",
        appConfig.KhachSanDb.ConnectionString);
    RuntimeConfiguration.ConfigureDQE<SQLServerDQEConfiguration>(p => 
        p.AddCatalogNameOverwrite(appConfig.KhachSanDb.DatabaseKey, appConfig.KhachSanDb.DatabaseValue));
}
catch (Exception ex)
{
    log.Error("Lỗi kết nối CSDL KhachSanDb", ex, LogType.ERROR);
}

// ─── Đăng ký services ──────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAppBuilder>(appBuilder);
builder.Services.AddDetection();

// Cấu hình hỗ trợ font Tiếng Việt đầy đủ không bị mã hóa
builder.Services.Configure<WebEncoderOptions>(options => 
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddControllersWithViews().AddNewtonsoftJson();
builder.Services.AddRazorPages();
builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/octet-stream" });
});

var app = builder.Build();

// ─── Pipeline ─────────────────────────────────────────────────────────────────
app.UseResponseCompression();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Fallback: tất cả routes không match API → Blazor WASM qua HomeController.ClientIndex
app.MapFallbackToController("ClientIndex", "Home");

app.Run();
