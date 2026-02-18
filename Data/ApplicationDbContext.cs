using Microsoft.EntityFrameworkCore;
using NovedadesVehiculos.Models;
namespace NovedadesVehiculos.Data
{
    

    public class ApplicationDbContext : DbContext
    {
        public DbSet<Vehiculo> Vehiculos { get; set; } = null!;
        public DbSet<Chofer> Choferes { get; set; } = null!;
        public DbSet<RegistroNovedad> RegistrosNovedades { get; set; } = null!;
        public DbSet<Comision> Comisiones { get; set; } = null!;
        public DbSet<CargaCombustible> CargasCombustible { get; set; } = null!;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RegistroNovedad>()
                .Property(r => r.ElementosVehiculo)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                );
        }

    }
}
