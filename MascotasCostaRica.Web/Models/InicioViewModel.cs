using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Web.Models;

// Datos del panel de inicio
public class InicioViewModel
{
    public int TotalDuennos { get; set; }

    public int TotalMascotas { get; set; }

    public int TotalCitasFuturas { get; set; }

    public List<CitaDto> ProximasCitas { get; set; } = [];

    public string? MensajeError { get; set; } // Se muestra si la API no esta disponible
}
