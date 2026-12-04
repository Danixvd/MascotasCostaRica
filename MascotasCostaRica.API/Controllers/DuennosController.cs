using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.API.Controllers;

[Route("api/[controller]")]
public class DuennosController : BaseApiController
{
    private const string MensajeNoExiste = "El dueño no existe.";

    private readonly IDuennoServicio _duennoServicio;
    private readonly IMascotaServicio _mascotaServicio;

    public DuennosController(IDuennoServicio duennoServicio, IMascotaServicio mascotaServicio) // Inyeccion de dependencias
    {
        _duennoServicio = duennoServicio;
        _mascotaServicio = mascotaServicio;
    }

    [HttpGet]
    [EndpointSummary("Lista todos los dueños")]
    public async Task<ActionResult<Respuesta<List<DuennoDto>>>> ObtenerDuennos(CancellationToken cancellationToken)
    {
        return Correcto(await _duennoServicio.ObtenerDuennosAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Obtiene un dueño por su id")]
    public async Task<ActionResult<Respuesta<DuennoDto>>> ObtenerDuennoPorId(int id, CancellationToken cancellationToken)
    {
        return CorrectoONoEncontrado(await _duennoServicio.ObtenerDuennoPorIdAsync(id, cancellationToken), MensajeNoExiste);
    }

    [HttpGet("{id:int}/Mascotas")]
    [EndpointSummary("Lista las mascotas de un dueño")]
    public async Task<ActionResult<Respuesta<List<MascotaDto>>>> ObtenerMascotasDelDuenno(int id, CancellationToken cancellationToken)
    {
        if (await _duennoServicio.ObtenerDuennoPorIdAsync(id, cancellationToken) is null)
        {
            return NotFound(new Respuesta<List<MascotaDto>>().Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado));
        }

        return Correcto(await _mascotaServicio.ObtenerMascotasPorDuennoAsync(id, cancellationToken));
    }

    [HttpPost]
    [EndpointSummary("Registra un nuevo dueño")]
    [EndpointDescription("El teléfono debe tener exactamente 8 dígitos.")]
    public async Task<ActionResult<Respuesta<DuennoDto>>> CrearDuenno(DuennoDto duenno, CancellationToken cancellationToken)
    {
        return Responder(await _duennoServicio.CrearDuennoAsync(duenno, cancellationToken));
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Actualiza un dueño")]
    public async Task<ActionResult<Respuesta<DuennoDto>>> ActualizarDuenno(int id, DuennoDto duenno, CancellationToken cancellationToken)
    {
        if (id != duenno.Id)
        {
            return IdNoCoincide<DuennoDto>();
        }

        return Responder(await _duennoServicio.ActualizarDuennoAsync(duenno, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Elimina un dueño")]
    [EndpointDescription("Solo se permite si el dueño no tiene mascotas registradas; de lo contrario responde 409.")]
    public async Task<ActionResult<Respuesta<DuennoDto>>> EliminarDuenno(int id, CancellationToken cancellationToken)
    {
        return Responder(await _duennoServicio.EliminarDuennoAsync(id, cancellationToken));
    }
}
