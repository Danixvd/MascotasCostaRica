using System.Diagnostics;
using MascotasCostaRica.Web.Models;
using MascotasCostaRica.Web.ServiciosApi;
using Microsoft.AspNetCore.Mvc;

namespace MascotasCostaRica.Web.Controllers;

public class HomeController : Controller
{
    private const int CantidadProximasCitas = 5;

    private readonly IDuennoApi _duennoApi;
    private readonly IMascotaApi _mascotaApi;
    private readonly ICitaApi _citaApi;

    public HomeController(IDuennoApi duennoApi, IMascotaApi mascotaApi, ICitaApi citaApi)
    {
        _duennoApi = duennoApi;
        _mascotaApi = mascotaApi;
        _citaApi = citaApi;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        // Las tres consultas son independientes, se ejecutan en paralelo
        var tareaDuennos = _duennoApi.ObtenerDuennosAsync(cancellationToken);
        var tareaMascotas = _mascotaApi.ObtenerMascotasAsync(cancellationToken);
        var tareaCitas = _citaApi.ObtenerCitasFuturasAsync(cancellationToken);
        await Task.WhenAll(tareaDuennos, tareaMascotas, tareaCitas);

        var duennos = await tareaDuennos;
        var mascotas = await tareaMascotas;
        var citas = await tareaCitas;

        var modelo = new InicioViewModel
        {
            TotalDuennos = duennos.Dato?.Count ?? 0,
            TotalMascotas = mascotas.Dato?.Count ?? 0,
            TotalCitasFuturas = citas.Dato?.Count ?? 0,
            ProximasCitas = citas.Dato?.Take(CantidadProximasCitas).ToList() ?? [],
            // Primer mensaje de error, si alguna consulta fallo (p. ej. la API no esta en ejecucion)
            MensajeError = new[] { duennos.EsCorrecto ? null : duennos.Mensaje,
                                   mascotas.EsCorrecto ? null : mascotas.Mensaje,
                                   citas.EsCorrecto ? null : citas.Mensaje }
                .FirstOrDefault(mensaje => mensaje is not null)
        };

        return View(modelo);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
