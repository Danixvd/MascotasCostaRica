namespace MascotasCostaRica.Domain;

/// <summary>
/// Representa una mascota atendida en la clinica, asociada a un dueño.
/// </summary>
public partial class Mascota
{
    /// <summary>
    /// Edad minima permitida para una mascota.
    /// </summary>
    public const int EdadMinima = 0;

    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Especie { get; set; } = null!;

    public int Edad { get; set; }

    public int FkDuenno { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Duenno FkDuennoNavigation { get; set; } = null!;

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();

    /// <summary>
    /// Valida que la edad de la mascota no sea negativa.
    /// </summary>
    /// <returns>true si la edad es mayor o igual a cero.</returns>
    public bool ValidarReglaNegocioEdad()
    {
        return Edad >= EdadMinima;
    }
}
