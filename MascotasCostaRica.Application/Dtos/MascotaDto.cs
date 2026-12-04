using System.ComponentModel.DataAnnotations;
using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Application.Dtos;

public class MascotaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especie es obligatoria.")]
    [StringLength(50, ErrorMessage = "La especie no puede superar los 50 caracteres.")]
    public string Especie { get; set; } = string.Empty;

    // int? para que [Required] detecte cuando no se envia la edad (con int llegaria 0 sin avisar)
    [Required(ErrorMessage = "La edad es obligatoria.")]
    [Range(Mascota.EdadMinima, Mascota.EdadMaxima, ErrorMessage = "La edad debe estar entre 0 y 150 años.")]
    public int? Edad { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un dueño.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un dueño.")]
    public int FkDuenno { get; set; }

    public DuennoDto? Duenno { get; set; } // Solo lectura: se llena desde la navegacion para mostrarlo en las tablas
}
