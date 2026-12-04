using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Infrastructure.Repository;

// El CRUD viene de IRepository<Mascota>; aqui se agregan solo las consultas propias de Mascota
public interface IMascotaRepository : IRepository<Mascota>
{
    /// <summary>
    /// Obtiene las mascotas de un dueño, ordenadas por nombre.
    /// </summary>
    /// <param name="duennoId">Id del dueño.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Lista de mascotas del dueño (vacia si no tiene).</returns>
    Task<List<Mascota>> ObtenerPorDuennoAsync(int duennoId, CancellationToken cancellationToken = default);
}
