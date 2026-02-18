using System.ComponentModel.DataAnnotations;
namespace NovedadesVehiculos.Models
{

    public enum TipoVehiculo
    {
        Auto,
        Camioneta,
        Moto,
        Camion
    }

    


public class Vehiculo
    {
        public int Id { get; set; }

        [Required]
        public string Patente { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public string Tipo { get; set; }

        public bool Activo { get; set; } = true;
    }

}