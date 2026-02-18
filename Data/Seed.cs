using Microsoft.EntityFrameworkCore;
using NovedadesVehiculos.Data;
using NovedadesVehiculos.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

        if (context.Choferes.Any() || context.Vehiculos.Any()) return; // Ya sembrado

        var choferes = new Chofer[]
        {
            new() { Legajo = "41074", NombreCompleto = "Gayan, Gaston Alejandro" },
            new() { Legajo = "49047", NombreCompleto = "Sandrin, Carlos" },
            
        };
        context.Choferes.AddRange(choferes);

        var vehiculos = new Vehiculo[]
        {
            new() { Patente = "EWI341", Tipo = "Camioneta", Modelo = "Ford Ranger" },
            new() { Patente = "DEF456", Tipo = "Camioneta", Modelo = "Toyota Hilux" },
            
        };
        context.Vehiculos.AddRange(vehiculos);

        context.SaveChanges();
    }
}