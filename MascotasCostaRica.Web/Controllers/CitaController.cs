using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Web.ServiciosApi;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.Web.Controllers;

public class CitaController : BaseController
{
    private readonly ICitaApi _citaApi;
    private readonly IMascotaApi _mascotaApi;

    public CitaController(ICitaApi citaApi, IMascotaApi mascotaApi)
    {
        _citaApi = citaApi;
        _mascotaApi = mascotaApi;
    }

    /// <summary>
    /// Pantalla de citas. Si se recibe mascotaId, se abre directamente la pestaña de historial de esa mascota.
    /// </summary>
    public async Task<IActionResult> Index(int mascotaId, CancellationToken cancellationToken)
    {
        var mascotas = await _mascotaApi.ObtenerMascotasAsync(cancellationToken);
        ViewBag.Mascotas = mascotas.Dato ?? []; // Para el historial y los select de los formularios
        ViewBag.MascotaId = mascotaId;
        return View();
    }

    // Citas futuras ordenadas por fecha (JSON para la tabla)
    public async Task<IActionResult> ObtenerCitasFuturas(CancellationToken cancellationToken)
    {
        return Json(await _citaApi.ObtenerCitasFuturasAsync(cancellationToken));
    }

    // Historial de citas de una mascota (JSON para la tabla)
    public async Task<IActionResult> ObtenerHistorial(int mascotaId, CancellationToken cancellationToken)
    {
        if (mascotaId <= 0)
        {
            return Json(new Respuesta<List<CitaDto>> { Dato = [] }); // Aun no se ha seleccionado mascota
        }

        return Json(await _citaApi.ObtenerHistorialPorMascotaAsync(mascotaId, cancellationToken));
    }

    public async Task<IActionResult> ObtenerCitaPorId(int id, CancellationToken cancellationToken)
    {
        return Json(await _citaApi.ObtenerCitaPorIdAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> CrearCita(CitaDto cita, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return RespuestaValidacion();
        }

        return Json(await _citaApi.CrearCitaAsync(cita, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> ActualizarCita(CitaDto cita, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return RespuestaValidacion();
        }

        return Json(await _citaApi.ActualizarCitaAsync(cita, cancellationToken));
    }

    [HttpDelete]
    public async Task<IActionResult> EliminarCita(int id, CancellationToken cancellationToken)
    {
        return Json(await _citaApi.EliminarCitaAsync(id, cancellationToken));
    }
}
