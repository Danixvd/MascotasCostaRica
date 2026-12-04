using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Repository;

// El CRUD lo hereda de Repository<Mascota>. Al eliminar una mascota, la BD borra en cascada sus citas
public class MascotaRepository : Repository<Mascota>, IMascotaRepository
{
    public MascotaRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Todas las lecturas de mascotas incluyen a su dueño, para mostrarlo en la tabla.
    /// </summary>
    /// <returns>Consulta base con el Include del dueño.</returns>
    protected override IQueryable<Mascota> Consulta()
    {
        return base.Consulta().Include(m => m.FkDuennoNavigation);
    }

    public async Task<List<Mascota>> ObtenerPorDuennoAsync(int duennoId, CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Where(m => m.FkDuenno == duennoId)
            .OrderBy(m => m.Nombre)
            .ToListAsync(cancellationToken);
    }
}
