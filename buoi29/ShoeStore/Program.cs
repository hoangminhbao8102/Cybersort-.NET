using ShoeStore.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton<ProductStore>();
var app = builder.Build();
app.UseStaticFiles();
app.MapGet("/", () => Results.Redirect("/home"));
app.MapRazorPages();
app.Run();
