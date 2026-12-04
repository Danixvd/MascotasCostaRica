namespace MascotasCostaRica.Application.Services;

// Abstraccion de la fecha actual: permite probar las reglas que dependen del tiempo (citas futuras)
// sin depender del reloj real del sistema
public interface IReloj
{
    /// <summary>
    /// Fecha y hora actual.
    /// </summary>
    DateTime Ahora { get; }
}

public class RelojSistema : IReloj
{
    public DateTime Ahora => DateTime.Now;
}
