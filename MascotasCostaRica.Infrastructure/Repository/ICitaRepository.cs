using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Infrastructure.Repository;

// El CRUD viene de IRepository<Cita>; aqui se agregan solo las consultas propias de Cita
public interface ICitaRepository : IRepository<Cita>
{
    /// <summary>
    /// Indica si la mascota ya tiene una cita en la misma fecha y hora.
    /// </summary>
    /// <param name="mascotaId">Id de la mascota.</param>
    /// <param name="fechaHora">Fecha y hora de la cita.</param>
    /// <param name="citaIdExcluir">Id de una cita a ignorar (la que se esta editando); 0 al crear.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>true si ya existe una cita para esa mascota en esa fecha y hora.</returns>
    Task<bool> ExisteCitaAsync(int mascotaId, DateTime fechaHora, int citaIdExcluir = 0, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene las citas posteriores a la fecha indicada, ordenadas de la mas proxima a la mas lejana.
    /// </summary>
    /// <param name="fechaActual">Fecha y hora de referencia.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Lista de citas futuras con su mascota y dueño.</returns>
    Task<List<Cita>> ObtenerFuturasAsync(DateTime fechaActual, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el historial de citas de una mascota, de la mas reciente a la mas antigua.
    /// </summary>
    /// <param name="mascotaId">Id de la mascota.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Lista de citas de la mascota (vacia si no tiene).</returns>
    Task<List<Cita>> ObtenerPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);
}
