using MascotasCostaRica.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.API.Controllers;

// Base comun de los controladores de la API: traduce la Respuesta<T> del servicio al codigo HTTP correspondiente.
// Evita repetir el mismo "if" en cada accion (principio DRY)
[ApiController]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Devuelve la respuesta del servicio con su codigo HTTP (200, 400, 404, 409 o 500).
    /// </summary>
    /// <typeparam name="T">Tipo del dato de la respuesta.</typeparam>
    /// <param name="respuesta">Respuesta generada por el servicio.</param>
    /// <returns>Resultado HTTP con la respuesta en el cuerpo.</returns>
    protected ActionResult<Respuesta<T>> Responder<T>(Respuesta<T> respuesta)
    {
        return StatusCode(respuesta.Codigo, respuesta);
    }

    /// <summary>
    /// Envuelve un dato de consulta en una Respuesta correcta (200).
    /// </summary>
    /// <typeparam name="T">Tipo del dato.</typeparam>
    /// <param name="dato">Dato a devolver.</param>
    /// <returns>Resultado HTTP 200 con la respuesta.</returns>
    protected ActionResult<Respuesta<T>> Correcto<T>(T dato)
    {
        return Ok(new Respuesta<T> { Dato = dato });
    }

    /// <summary>
    /// Devuelve 200 con el dato si existe, o 404 con un mensaje si es null.
    /// </summary>
    /// <typeparam name="T">Tipo del dato.</typeparam>
    /// <param name="dato">Dato consultado; null si no existe.</param>
    /// <param name="mensajeNoExiste">Mensaje para el caso en que no exista.</param>
    /// <returns>Resultado HTTP 200 o 404.</returns>
    protected ActionResult<Respuesta<T>> CorrectoONoEncontrado<T>(T? dato, string mensajeNoExiste) where T : class
    {
        if (dato is null)
        {
            return NotFound(new Respuesta<T>().Error(mensajeNoExiste, CodigosRespuesta.NoEncontrado));
        }

        return Correcto(dato);
    }

    /// <summary>
    /// Respuesta 400 cuando el id de la ruta no coincide con el id del cuerpo en un PUT.
    /// </summary>
    /// <typeparam name="T">Tipo del dato.</typeparam>
    /// <returns>Resultado HTTP 400.</returns>
    protected ActionResult<Respuesta<T>> IdNoCoincide<T>()
    {
        return BadRequest(new Respuesta<T>().Error("El id de la ruta no coincide con el id del registro.", CodigosRespuesta.SolicitudInvalida));
    }
}
