namespace NovedadesVehiculos.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Comision
    {
        public int Id { get; set; }

        [Required]
        public DateTime FechaHoraSalida { get; set; }

        public DateTime? FechaHoraRetornoComision { get; set; }

        [Required]
        public string Descripcion { get; set; }

        // Relación
        public int RegistroNovedadId { get; set; }
        public RegistroNovedad RegistroNovedad { get; set; }

        public List<CargaCombustible> CargasCombustible { get; set; } = new();
    }

}
