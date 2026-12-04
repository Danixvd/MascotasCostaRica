using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Web.ServiciosApi;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.Web.Controllers;

// Controla las peticiones de la pantalla de dueños. No contiene logica de negocio: la delega a la API.
public class DuennoController : BaseController
{
    private readonly IDuennoApi _duennoApi;

    public DuennoController(IDuennoApi duennoApi) // Inyeccion de dependencias
    {
        _duennoApi = duennoApi;
    }

    public IActionResult Index()
    {
        return View();
    }

    // Devuelve JSON para la tabla (DataTables)
    public async Task<IActionResult> ObtenerDuennos(CancellationToken cancellationToken)
    {
        return Json(await _duennoApi.ObtenerDuennosAsync(cancellationToken));
    }

    public async Task<IActionResult> ObtenerDuennoPorId(int id, CancellationToken cancellationToken)
    {
        return Json(await _duennoApi.ObtenerDuennoPorIdAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> CrearDuenno(DuennoDto duenno, CancellationToken cancellationToken) // Model binding desde el formulario
    {
        if (!ModelState.IsValid)
        {
            return RespuestaValidacion();
        }

        return Json(await _duennoApi.CrearDuennoAsync(duenno, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> ActualizarDuenno(DuennoDto duenno, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return RespuestaValidacion();
        }

        return Json(await _duennoApi.ActualizarDuennoAsync(duenno, cancellationToken));
    }

    [HttpDelete]
    public async Task<IActionResult> EliminarDuenno(int id, CancellationToken cancellationToken)
    {
        return Json(await _duennoApi.EliminarDuennoAsync(id, cancellationToken));
    }
}
