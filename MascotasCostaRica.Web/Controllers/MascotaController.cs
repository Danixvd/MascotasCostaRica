using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Web.ServiciosApi;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.Web.Controllers;

public class MascotaController : BaseController
{
    private readonly IMascotaApi _mascotaApi;
    private readonly IDuennoApi _duennoApi;

    public MascotaController(IMascotaApi mascotaApi, IDuennoApi duennoApi)
    {
        _mascotaApi = mascotaApi;
        _duennoApi = duennoApi;
    }

    /// <summary>
    /// Pantalla de mascotas. Si se recibe duennoId, la tabla se filtra por ese dueño.
    /// </summary>
    public async Task<IActionResult> Index(int duennoId, CancellationToken cancellationToken)
    {
        var duennos = await _duennoApi.ObtenerDuennosAsync(cancellationToken);
        ViewBag.Duennos = duennos.Dato ?? []; // Para el filtro y los select de los formularios
        ViewBag.DuennoId = duennoId;
        return View();
    }

    // Devuelve JSON para la tabla. duennoId = 0 trae todas las mascotas
    public async Task<IActionResult> ObtenerMascotas(int duennoId, CancellationToken cancellationToken)
    {
        var respuesta = duennoId > 0
            ? await _mascotaApi.ObtenerMascotasPorDuennoAsync(duennoId, cancellationToken)
            : await _mascotaApi.ObtenerMascotasAsync(cancellationToken);

        return Json(respuesta);
    }

    public async Task<IActionResult> ObtenerMascotaPorId(int id, CancellationToken cancellationToken)
    {
        return Json(await _mascotaApi.ObtenerMascotaPorIdAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> CrearMascota(MascotaDto mascota, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return RespuestaValidacion();
        }

        return Json(await _mascotaApi.CrearMascotaAsync(mascota, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> ActualizarMascota(MascotaDto mascota, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return RespuestaValidacion();
        }

        return Json(await _mascotaApi.ActualizarMascotaAsync(mascota, cancellationToken));
    }

    [HttpDelete]
    public async Task<IActionResult> EliminarMascota(int id, CancellationToken cancellationToken)
    {
        return Json(await _mascotaApi.EliminarMascotaAsync(id, cancellationToken));
    }
}
