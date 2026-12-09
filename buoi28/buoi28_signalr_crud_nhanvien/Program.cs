using NhanVienRealtime.Components;
using NhanVienRealtime.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSignalR();
builder.Services.AddHttpClient("api-nhanvien", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["NhanVienApi"] ?? "https://svcy.myclass.vn/api/");
    client.Timeout = TimeSpan.FromSeconds(20);
});
var app = builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapHub<NhanVienHub>("/nhanvien-hub");
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
