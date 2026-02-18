namespace NovedadesVehiculos.Models
{
    using System.ComponentModel.DataAnnotations;

    public class CargaCombustible
    {
        public int Id { get; set; }

        [Required]
        public DateTime FechaHora { get; set; }

        [Required]
        public decimal Cantidad { get; set; }

        public string Estacion { get; set; }

        // Relación
        public int ComisionId { get; set; }
        public Comision Comision { get; set; }
    }

}
