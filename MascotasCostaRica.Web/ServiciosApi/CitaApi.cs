using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Web.ServiciosApi;

public interface ICitaApi
{
    Task<Respuesta<List<CitaDto>>> ObtenerCitasFuturasAsync(CancellationToken cancellationToken = default);
    Task<Respuesta<List<CitaDto>>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> ObtenerCitaPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> CrearCitaAsync(CitaDto cita, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> ActualizarCitaAsync(CitaDto cita, CancellationToken cancellationToken = default);
    Task<Respuesta<CitaDto>> EliminarCitaAsync(int id, CancellationToken cancellationToken = default);
}

// Cliente de los endpoints api/Citas (y api/Mascotas/{id}/Citas para el historial)
public class CitaApi : ApiClienteBase, ICitaApi
{
    private const string Ruta = "api/Citas";

    public CitaApi(HttpClient httpClient, ILogger<CitaApi> logger) : base(httpClient, logger)
    {
    }

    public Task<Respuesta<List<CitaDto>>> ObtenerCitasFuturasAsync(CancellationToken cancellationToken = default)
        => GetAsync<List<CitaDto>>($"{Ruta}/Futuras", cancellationToken);

    public Task<Respuesta<List<CitaDto>>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
        => GetAsync<List<CitaDto>>($"api/Mascotas/{mascotaId}/Citas", cancellationToken);

    public Task<Respuesta<CitaDto>> ObtenerCitaPorIdAsync(int id, CancellationToken cancellationToken = default)
        => GetAsync<CitaDto>($"{Ruta}/{id}", cancellationToken);

    public Task<Respuesta<CitaDto>> CrearCitaAsync(CitaDto cita, CancellationToken cancellationToken = default)
        => PostAsync(Ruta, cita, cancellationToken);

    public Task<Respuesta<CitaDto>> ActualizarCitaAsync(CitaDto cita, CancellationToken cancellationToken = default)
        => PutAsync($"{Ruta}/{cita.Id}", cita, cancellationToken);

    public Task<Respuesta<CitaDto>> EliminarCitaAsync(int id, CancellationToken cancellationToken = default)
        => DeleteAsync<CitaDto>($"{Ruta}/{id}", cancellationToken);
}
