using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Repository;

// El CRUD lo hereda de Repository<Cita>; solo se define lo que es propio de Cita
public class CitaRepository : Repository<Cita>, ICitaRepository
{
    public CitaRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Todas las lecturas de citas incluyen la mascota y su dueño, para mostrarlos en la tabla.
    /// </summary>
    /// <returns>Consulta base con los Include de mascota y dueño.</returns>
    protected override IQueryable<Cita> Consulta()
    {
        return base.Consulta()
            .Include(c => c.FkMascotaNavigation)
                .ThenInclude(m => m.FkDuennoNavigation);
    }

    public async Task<bool> ExisteCitaAsync(int mascotaId, DateTime fechaHora, int citaIdExcluir = 0, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .AnyAsync(c => c.FkMascota == mascotaId
                && c.FechaHora == fechaHora
                && c.Id != citaIdExcluir, cancellationToken);
    }

    public async Task<List<Cita>> ObtenerFuturasAsync(DateTime fechaActual, CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Where(c => c.FechaHora > fechaActual)
            .OrderBy(c => c.FechaHora)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Cita>> ObtenerPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Where(c => c.FkMascota == mascotaId)
            .OrderByDescending(c => c.FechaHora)
            .ToListAsync(cancellationToken);
    }
}
