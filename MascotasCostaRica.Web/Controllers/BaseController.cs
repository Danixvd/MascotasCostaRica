using MascotasCostaRica.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.Web.Controllers;

// Base de los controladores MVC con utilidades comunes
public abstract class BaseController : Controller
{
    /// <summary>
    /// Convierte los errores de validacion del ModelState (DataAnnotations de los DTOs) en una Respuesta de error,
    /// para que el JavaScript la maneje igual que las respuestas de la API.
    /// </summary>
    /// <returns>JSON con la Respuesta de error y todos los mensajes de validacion.</returns>
    protected JsonResult RespuestaValidacion()
    {
        var mensajes = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct();

        return Json(new Respuesta<object>().Error(string.Join(" ", mensajes), CodigosRespuesta.SolicitudInvalida));
    }
}
