using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.API.Controllers;

[Route("api/[controller]")]
public class CitasController : BaseApiController
{
    private readonly ICitaServicio _citaServicio;

    public CitasController(ICitaServicio citaServicio)
    {
        _citaServicio = citaServicio;
    }

    [HttpGet]
    [EndpointSummary("Lista todas las citas")]
    public async Task<ActionResult<Respuesta<List<CitaDto>>>> ObtenerCitas(CancellationToken cancellationToken)
    {
        return Correcto(await _citaServicio.ObtenerCitasAsync(cancellationToken));
    }

    [HttpGet("Futuras")]
    [EndpointSummary("Lista las citas futuras ordenadas por fecha")]
    public async Task<ActionResult<Respuesta<List<CitaDto>>>> ObtenerCitasFuturas(CancellationToken cancellationToken)
    {
        return Correcto(await _citaServicio.ObtenerCitasFuturasAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Obtiene una cita por su id")]
    public async Task<ActionResult<Respuesta<CitaDto>>> ObtenerCitaPorId(int id, CancellationToken cancellationToken)
    {
        return CorrectoONoEncontrado(await _citaServicio.ObtenerCitaPorIdAsync(id, cancellationToken), "La cita no existe.");
    }

    [HttpPost]
    [EndpointSummary("Agenda una nueva cita")]
    [EndpointDescription("La fecha debe ser futura y la mascota no puede tener otra cita a la misma fecha y hora (409).")]
    public async Task<ActionResult<Respuesta<CitaDto>>> CrearCita(CitaDto cita, CancellationToken cancellationToken)
    {
        return Responder(await _citaServicio.CrearCitaAsync(cita, cancellationToken));
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza una cita")]
    public async Task<ActionResult<Respuesta<CitaDto>>> ActualizarCita(int id, CitaDto cita, CancellationToken cancellationToken)
    {
        if (id != cita.Id)
        {
            return IdNoCoincide<CitaDto>();
        }

        return Responder(await _citaServicio.ActualizarCitaAsync(cita, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Elimina una cita")]
    public async Task<ActionResult<Respuesta<CitaDto>>> EliminarCita(int id, CancellationToken cancellationToken)
    {
        return Responder(await _citaServicio.EliminarCitaAsync(id, cancellationToken));
    }
}
