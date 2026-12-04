using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Infrastructure.Repository;

// Principio SOLID, I: segregacion de interfaces. El CRUD viene de IRepository<Duenno>;
// aqui se agregan solo las consultas propias de Duenno
public interface IDuennoRepository : IRepository<Duenno>
{
    /// <summary>
    /// Indica si el dueño tiene al menos una mascota registrada.
    /// </summary>
    /// <param name="duennoId">Id del dueño.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>true si el dueño tiene mascotas.</returns>
    Task<bool> TieneMascotasAsync(int duennoId, CancellationToken cancellationToken = default);
}
