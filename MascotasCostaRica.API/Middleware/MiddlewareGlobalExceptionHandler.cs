using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.API.Middleware;

// Captura cualquier excepcion no controlada de la peticion y la devuelve como JSON con la misma estructura
// Respuesta<T> que usan los servicios, asi el cliente (MVC) siempre recibe el mismo formato.
// Las reglas de negocio NO llegan aqui: esas se devuelven como Respuesta con EsCorrecto = false.
public class MiddlewareGlobalExceptionHandler
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MiddlewareGlobalExceptionHandler> _logger;

    public MiddlewareGlobalExceptionHandler(RequestDelegate next, ILogger<MiddlewareGlobalExceptionHandler> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // Cualquier error que ocurra en la peticion cae en el catch
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado en {Metodo} {Ruta}", context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var codigo = exception switch
        {
            // Aqui se pueden agregar mas tipos de excepciones
            KeyNotFoundException => StatusCodes.Status404NotFound,
            NotImplementedException => StatusCodes.Status501NotImplemented,
            OperationCanceledException => StatusCodes.Status499ClientClosedRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        // No se expone el detalle de la excepcion al cliente; queda en el log
        var respuesta = new Respuesta<object>().Error("Ocurrió un error inesperado. Intente de nuevo.", codigo);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = codigo;
        await context.Response.WriteAsJsonAsync(respuesta);
    }
}
