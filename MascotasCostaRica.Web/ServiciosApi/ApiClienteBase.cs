using System.Net.Http.Json;
using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Web.ServiciosApi;

// Base de los clientes de la API. Centraliza las llamadas HTTP y el manejo de errores de conexion,
// asi los clientes especificos solo indican la ruta y el tipo de dato (principio DRY).
// La API siempre responde con la estructura Respuesta<T>, incluso cuando el codigo HTTP es de error.
public abstract class ApiClienteBase
{
    private const string MensajeSinConexion = "No se pudo conectar con la API. Verifique que esté en ejecución.";

    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;

    protected ApiClienteBase(HttpClient httpClient, ILogger logger) // El HttpClient lo crea y configura IHttpClientFactory
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    protected Task<Respuesta<T>> GetAsync<T>(string ruta, CancellationToken cancellationToken)
    {
        return EnviarAsync<T>(() => _httpClient.GetAsync(ruta, cancellationToken), cancellationToken);
    }

    protected Task<Respuesta<T>> PostAsync<T>(string ruta, T dato, CancellationToken cancellationToken)
    {
        return EnviarAsync<T>(() => _httpClient.PostAsJsonAsync(ruta, dato, cancellationToken), cancellationToken);
    }

    protected Task<Respuesta<T>> PutAsync<T>(string ruta, T dato, CancellationToken cancellationToken)
    {
        return EnviarAsync<T>(() => _httpClient.PutAsJsonAsync(ruta, dato, cancellationToken), cancellationToken);
    }

    protected Task<Respuesta<T>> DeleteAsync<T>(string ruta, CancellationToken cancellationToken)
    {
        return EnviarAsync<T>(() => _httpClient.DeleteAsync(ruta, cancellationToken), cancellationToken);
    }

    /// <summary>
    /// Ejecuta la peticion y convierte la respuesta JSON de la API en Respuesta&lt;T&gt;.
    /// Si la API no esta disponible o responde algo inesperado, devuelve una Respuesta de error en vez de lanzar una excepcion.
    /// </summary>
    /// <typeparam name="T">Tipo del dato esperado.</typeparam>
    /// <param name="peticion">Funcion que realiza la llamada HTTP.</param>
    /// <param name="cancellationToken">Token para cancelar la lectura.</param>
    /// <returns>La respuesta de la API, o una respuesta de error.</returns>
    private async Task<Respuesta<T>> EnviarAsync<T>(Func<Task<HttpResponseMessage>> peticion, CancellationToken cancellationToken)
    {
        try
        {
            using var respuestaHttp = await peticion();

            var respuesta = await respuestaHttp.Content.ReadFromJsonAsync<Respuesta<T>>(cancellationToken);

            return respuesta ?? new Respuesta<T>().Error("La API devolvió una respuesta vacía.", (int)respuestaHttp.StatusCode);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "No se pudo conectar con la API");
            return new Respuesta<T>().Error(MensajeSinConexion, StatusCodes.Status503ServiceUnavailable);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "La API no respondió a tiempo");
            return new Respuesta<T>().Error("La API tardó demasiado en responder.", StatusCodes.Status504GatewayTimeout);
        }
        catch (System.Text.Json.JsonException ex)
        {
            _logger.LogError(ex, "La API devolvió un formato inesperado");
            return new Respuesta<T>().Error("La API devolvió una respuesta con formato inesperado.", CodigosRespuesta.ErrorInterno);
        }
    }
}
