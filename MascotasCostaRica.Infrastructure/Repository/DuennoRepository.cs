using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Repository;

// El CRUD lo hereda de Repository<Duenno>. La BD no permite eliminar un dueño con mascotas (ON DELETE RESTRICT)
public class DuennoRepository : Repository<Duenno>, IDuennoRepository
{
    public DuennoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> TieneMascotasAsync(int duennoId, CancellationToken cancellationToken = default)
    {
        return await _context.Mascotas
            .AsNoTracking()
            .AnyAsync(m => m.FkDuenno == duennoId, cancellationToken);
    }
}
