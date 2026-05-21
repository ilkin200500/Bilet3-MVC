using Bilet3.DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ScenicDbContext>(options =>
{
    options.UseSqlServer("Server=LENOVO\\SQLEXPRESS01;Database=MemberDb;Trusted_Connection=True;TrustServerCertificate=True");
});
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
app.MapControllerRoute(
    
    name:"default",
    pattern:"{controller=Home}/{action=index}"
    );


app.Run();
