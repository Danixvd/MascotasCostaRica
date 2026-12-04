using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface IDuennoServicio
{
    Task<List<DuennoDto>> ObtenerDuennosAsync(CancellationToken cancellationToken = default);
    Task<DuennoDto?> ObtenerDuennoPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Respuesta<DuennoDto>> CrearDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default);
    Task<Respuesta<DuennoDto>> ActualizarDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default);
    Task<Respuesta<DuennoDto>> EliminarDuennoAsync(int id, CancellationToken cancellationToken = default);
}
