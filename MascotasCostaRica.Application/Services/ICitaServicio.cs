using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface ICitaServicio
{
    Task<List<CitaDto>> ObtenerCitasAsync(CancellationToken cancellationToken = default);
    Task<CitaDto?> ObtenerCitaPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<CitaDto>> ObtenerCitasFuturasAsync(CancellationToken cancellationToken = default);
    Task<List<CitaDto>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> CrearCitaAsync(CitaDto cita, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> ActualizarCitaAsync(CitaDto cita, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> EliminarCitaAsync(int id, CancellationToken cancellationToken = default);
}
