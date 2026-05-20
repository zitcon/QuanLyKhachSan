using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using QuanLyKhachSan.Client;
using QuanLyKhachSan.Client.Core.Providers;
using Vinahelp.NetCore.Logs;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ─── WriteLog (singleton dùng chung trong Client) ─────────────────────────────
builder.Services.AddSingleton<WriteLog>(sp => new WriteLog(new LogCoreConfig
{
    UseMail    = false,
    UseSlack   = false,
    UseDiscord = false,
}));

// ─── HttpClient gốc (dùng cho tất cả providers) ──────────────────────────────
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress),
    Timeout     = TimeSpan.FromSeconds(60),
});

// ─── Client Providers (Scoped) ────────────────────────────────────────────────
// Mỗi provider nhận HttpClient (BaseAddress = Server) + WriteLog
builder.Services.AddScoped<CustomerClientProvider>(sp =>
{
    var http = sp.GetRequiredService<HttpClient>();
    var log  = sp.GetRequiredService<WriteLog>();
    return new CustomerClientProvider(http, log);
});

builder.Services.AddScoped<RoomClientProvider>(sp =>
{
    var http = sp.GetRequiredService<HttpClient>();
    var log  = sp.GetRequiredService<WriteLog>();
    return new RoomClientProvider(http, log);
});

builder.Services.AddScoped<BookingClientProvider>(sp =>
{
    var http = sp.GetRequiredService<HttpClient>();
    var log  = sp.GetRequiredService<WriteLog>();
    return new BookingClientProvider(http, log);
});

await builder.Build().RunAsync();
