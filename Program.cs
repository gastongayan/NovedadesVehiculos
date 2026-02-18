using Microsoft.EntityFrameworkCore;
using NovedadesVehiculos.Data;
using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Rotativa
var rotativaPath = Path.Combine(app.Environment.WebRootPath, "Rotativa");
if (!Directory.Exists(rotativaPath))
{
    Directory.CreateDirectory(rotativaPath);
}
RotativaConfiguration.Setup(app.Environment.WebRootPath);

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Sembrado
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}

// Ruta predeterminada
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=RegistrosNovedades}/{action=Index}/{id?}");

app.Run();