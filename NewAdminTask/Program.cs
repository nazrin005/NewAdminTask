using Microsoft.EntityFrameworkCore;
using NewAdminTask.DAL;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{Controller=Dashboard}/{Action=Index}/{Id?}");
app.MapControllerRoute(name: "Default", pattern: "{Controller=Home}/{Action=Index}/{Id?}");

app.Run();