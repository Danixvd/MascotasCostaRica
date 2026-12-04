namespace MascotasCostaRica.Domain;

/// <summary>
/// Representa una cita medica de una mascota.
/// </summary>
public partial class Cita
{
    public int Id { get; set; }

    public int FkMascota { get; set; }

    public DateTime FechaHora { get; set; }

    public string Motivo { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public virtual Mascota FkMascotaNavigation { get; set; } = null!;

    /// <summary>
    /// Valida que la cita se agende en una fecha y hora posterior a la actual.
    /// La fecha actual se recibe por parametro para poder probar la regla sin depender del reloj del sistema.
    /// </summary>
    /// <param name="fechaActual">Fecha y hora de referencia (normalmente DateTime.Now).</param>
    /// <returns>true si la cita es en el futuro.</returns>
    public bool ValidarReglaNegocioFechaFutura(DateTime fechaActual)
    {
        return FechaHora > fechaActual;
    }
}
