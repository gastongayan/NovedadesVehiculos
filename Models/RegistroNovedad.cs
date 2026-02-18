using NovedadesVehiculos.Models;
using System.ComponentModel.DataAnnotations;
public enum NivelFluido
{
    Bajo,
    Medio,
    Alto,
    Completo
}



public class RegistroNovedad
{
    public int Id { get; set; }

    [Required]
    public int ChoferId { get; set; }
    public Chofer Chofer { get; set; }

    [Required]
    public int VehiculoId { get; set; }
    public Vehiculo Vehiculo { get; set; }

    // 🔹 MANTENEMOS TUS NOMBRES ORIGINALES
    public DateTime FechaHoraCargo { get; set; } = DateTime.Now;

    public DateTime? FechaHoraRetorno { get; set; }

    public int KilometrajeInicial { get; set; }

    public int? KilometrajeFinal { get; set; }

    public int CombustibleInicial { get; set; }

    public int? CombustibleFinal { get; set; }

    // FLUIDOS SEPARADOS
    public NivelFluido Aceite { get; set; }
    public NivelFluido Refrigerante { get; set; }
    public NivelFluido LiquidoHidraulico { get; set; }

    // CHECKLIST
    public List<string> ElementosVehiculo { get; set; } = new();

    // 🔹 MANTENEMOS EL NOMBRE QUE USA TU VISTA
    public bool Completado { get; set; } = false;

    public List<Comision> Comisiones { get; set; } = new();
}

