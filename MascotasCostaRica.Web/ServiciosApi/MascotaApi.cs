using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Web.ServiciosApi;

public interface IMascotaApi
{
    Task<Respuesta<List<MascotaDto>>> ObtenerMascotasAsync(CancellationToken cancellationToken = default);
    Task<Respuesta<List<MascotaDto>>> ObtenerMascotasPorDuennoAsync(int duennoId, CancellationToken cancellationToken = default);
    Task<Respuesta<MascotaDto>> ObtenerMascotaPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default);
    Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default);
    Task<Respuesta<MascotaDto>> EliminarMascotaAsync(int id, CancellationToken cancellationToken = default);
}

// Cliente de los endpoints api/Mascotas (y api/Duennos/{id}/Mascotas)
public class MascotaApi : ApiClienteBase, IMascotaApi
{
    private const string Ruta = "api/Mascotas";

    public MascotaApi(HttpClient httpClient, ILogger<MascotaApi> logger) : base(httpClient, logger)
    {
    }

    public Task<Respuesta<List<MascotaDto>>> ObtenerMascotasAsync(CancellationToken cancellationToken = default)
        => GetAsync<List<MascotaDto>>(Ruta, cancellationToken);

    public Task<Respuesta<List<MascotaDto>>> ObtenerMascotasPorDuennoAsync(int duennoId, CancellationToken cancellationToken = default)
        => GetAsync<List<MascotaDto>>($"api/Duennos/{duennoId}/Mascotas", cancellationToken);

    public Task<Respuesta<MascotaDto>> ObtenerMascotaPorIdAsync(int id, CancellationToken cancellationToken = default)
        => GetAsync<MascotaDto>($"{Ruta}/{id}", cancellationToken);

    public Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default)
        => PostAsync(Ruta, mascota, cancellationToken);

    public Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default)
        => PutAsync($"{Ruta}/{mascota.Id}", mascota, cancellationToken);

    public Task<Respuesta<MascotaDto>> EliminarMascotaAsync(int id, CancellationToken cancellationToken = default)
        => DeleteAsync<MascotaDto>($"{Ruta}/{id}", cancellationToken);
}
