using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ZSK.Data;

var builder = WebApplication.CreateBuilder(args);

// Datenbank-Kontext registrieren
builder.Services.AddDbContext<ZSKContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ZSKContext") 
        ?? throw new InvalidOperationException("Connection string 'ZSKContext' not found.")));

// MVC Services hinzufügen (NUR MVC, keine Razor Pages)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// HTTP Request Pipeline konfigurieren
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Standard MVC Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
