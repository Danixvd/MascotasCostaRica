using System.Text.RegularExpressions;

namespace MascotasCostaRica.Domain;

/// <summary>
/// Representa al dueño (cliente) de una o varias mascotas.
/// </summary>
public partial class Duenno
{
    /// <summary>
    /// Formato valido del telefono: exactamente 8 digitos (formato de Costa Rica).
    /// </summary>
    public const string FormatoTelefono = @"^\d{8}$";

    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();

    /// <summary>
    /// Valida que el telefono tenga exactamente 8 digitos.
    /// </summary>
    /// <returns>true si el telefono tiene un formato valido.</returns>
    public bool ValidarReglaNegocioTelefono()
    {
        return !string.IsNullOrWhiteSpace(Telefono) && Regex.IsMatch(Telefono, FormatoTelefono);
    }
}
