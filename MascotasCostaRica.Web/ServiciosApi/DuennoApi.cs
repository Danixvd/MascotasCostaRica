using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Web.ServiciosApi;

public interface IDuennoApi
{
    Task<Respuesta<List<DuennoDto>>> ObtenerDuennosAsync(CancellationToken cancellationToken = default);
    Task<Respuesta<DuennoDto>> ObtenerDuennoPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Respuesta<DuennoDto>> CrearDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default);
    Task<Respuesta<DuennoDto>> ActualizarDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default);
    Task<Respuesta<DuennoDto>> EliminarDuennoAsync(int id, CancellationToken cancellationToken = default);
}

// Cliente de los endpoints api/Duennos
public class DuennoApi : ApiClienteBase, IDuennoApi
{
    private const string Ruta = "api/Duennos";

    public DuennoApi(HttpClient httpClient, ILogger<DuennoApi> logger) : base(httpClient, logger)
    {
    }

    public Task<Respuesta<List<DuennoDto>>> ObtenerDuennosAsync(CancellationToken cancellationToken = default)
        => GetAsync<List<DuennoDto>>(Ruta, cancellationToken);

    public Task<Respuesta<DuennoDto>> ObtenerDuennoPorIdAsync(int id, CancellationToken cancellationToken = default)
        => GetAsync<DuennoDto>($"{Ruta}/{id}", cancellationToken);

    public Task<Respuesta<DuennoDto>> CrearDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default)
        => PostAsync(Ruta, duenno, cancellationToken);

    public Task<Respuesta<DuennoDto>> ActualizarDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default)
        => PutAsync($"{Ruta}/{duenno.Id}", duenno, cancellationToken);

    public Task<Respuesta<DuennoDto>> EliminarDuennoAsync(int id, CancellationToken cancellationToken = default)
        => DeleteAsync<DuennoDto>($"{Ruta}/{id}", cancellationToken);
}
