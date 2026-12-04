using System.ComponentModel.DataAnnotations;

namespace MascotasCostaRica.Application.Dtos;

public class CitaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debe seleccionar una mascota.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una mascota.")]
    public int FkMascota { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    public DateTime FechaHora { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [StringLength(250, ErrorMessage = "El motivo no puede superar los 250 caracteres.")]
    public string Motivo { get; set; } = string.Empty;

    public MascotaDto? Mascota { get; set; } // Solo lectura: incluye la mascota y su dueño para mostrarlos en las tablas
}
