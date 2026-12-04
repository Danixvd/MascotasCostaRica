using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.API.Controllers;

[Route("api/[controller]")]
public class MascotasController : BaseApiController
{
    private const string MensajeNoExiste = "La mascota no existe.";

    private readonly IMascotaServicio _mascotaServicio;
    private readonly ICitaServicio _citaServicio;

    public MascotasController(IMascotaServicio mascotaServicio, ICitaServicio citaServicio)
    {
        _mascotaServicio = mascotaServicio;
        _citaServicio = citaServicio;
    }

    [HttpGet]
    [EndpointSummary("Lista todas las mascotas con su dueño")]
    public async Task<ActionResult<Respuesta<List<MascotaDto>>>> ObtenerMascotas(CancellationToken cancellationToken)
    {
        return Correcto(await _mascotaServicio.ObtenerMascotasAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Obtiene una mascota por su id")]
    public async Task<ActionResult<Respuesta<MascotaDto>>> ObtenerMascotaPorId(int id, CancellationToken cancellationToken)
    {
        return CorrectoONoEncontrado(await _mascotaServicio.ObtenerMascotaPorIdAsync(id, cancellationToken), MensajeNoExiste);
    }

    [HttpGet("{id:int}/Citas")]
    [EndpointSummary("Historial de citas de una mascota")]
    [EndpointDescription("Devuelve todas las citas de la mascota, de la más reciente a la más antigua.")]
    public async Task<ActionResult<Respuesta<List<CitaDto>>>> ObtenerHistorialDeCitas(int id, CancellationToken cancellationToken)
    {
        if (await _mascotaServicio.ObtenerMascotaPorIdAsync(id, cancellationToken) is null)
        {
            return NotFound(new Respuesta<List<CitaDto>>().Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado));
        }

        return Correcto(await _citaServicio.ObtenerHistorialPorMascotaAsync(id, cancellationToken));
    }

    [HttpPost]
    [EndpointSummary("Registra una nueva mascota")]
    [EndpointDescription("La edad no puede ser negativa y el dueño debe existir.")]
    public async Task<ActionResult<Respuesta<MascotaDto>>> CrearMascota(MascotaDto mascota, CancellationToken cancellationToken)
    {
        return Responder(await _mascotaServicio.CrearMascotaAsync(mascota, cancellationToken));
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza una mascota")]
    public async Task<ActionResult<Respuesta<MascotaDto>>> ActualizarMascota(int id, MascotaDto mascota, CancellationToken cancellationToken)
    {
        if (id != mascota.Id)
        {
            return IdNoCoincide<MascotaDto>();
        }

        return Responder(await _mascotaServicio.ActualizarMascotaAsync(mascota, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Elimina una mascota")]
    [EndpointDescription("También elimina su historial de citas.")]
    public async Task<ActionResult<Respuesta<MascotaDto>>> EliminarMascota(int id, CancellationToken cancellationToken)
    {
        return Responder(await _mascotaServicio.EliminarMascotaAsync(id, cancellationToken));
    }
}
