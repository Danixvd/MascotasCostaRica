using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface IMascotaServicio
{
    Task<List<MascotaDto>> ObtenerMascotasAsync(CancellationToken cancellationToken = default);
    Task<MascotaDto?> ObtenerMascotaPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<MascotaDto>> ObtenerMascotasPorDuennoAsync(int duennoId, CancellationToken cancellationToken = default);
    Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default);
    Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default);
    Task<Respuesta<MascotaDto>> EliminarMascotaAsync(int id, CancellationToken cancellationToken = default);
}
