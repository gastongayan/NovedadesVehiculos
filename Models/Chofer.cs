using System.ComponentModel.DataAnnotations;
namespace NovedadesVehiculos.Models
{

    public class Chofer
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; }

        [Required]
        public string Legajo { get; set; }

        public List<RegistroNovedad> Registros { get; set; } = new();
    }
}