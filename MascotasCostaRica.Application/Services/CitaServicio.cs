using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Application.Services;

public class CitaServicio : ICitaServicio
{
    private const string MensajeNoExiste = "La cita no existe.";
    private const string MensajeCitaDuplicada = "La mascota ya tiene una cita agendada en esa misma fecha y hora.";

    private readonly ICitaRepository _citaRepository;
    private readonly IMascotaRepository _mascotaRepository;
    private readonly IMapper _mapper;
    private readonly IReloj _reloj;

    public CitaServicio(ICitaRepository citaRepository, IMascotaRepository mascotaRepository, IMapper mapper, IReloj reloj)
    {
        _citaRepository = citaRepository;
        _mascotaRepository = mascotaRepository;
        _mapper = mapper;
        _reloj = reloj;
    }

    public async Task<List<CitaDto>> ObtenerCitasAsync(CancellationToken cancellationToken = default)
    {
        var citas = await _citaRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<CitaDto>>(citas.OrderByDescending(c => c.FechaHora));
    }

    public async Task<CitaDto?> ObtenerCitaPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var cita = await _citaRepository.GetByIdAsync(id, cancellationToken);
        return _mapper.Map<CitaDto?>(cita);
    }

    public async Task<List<CitaDto>> ObtenerCitasFuturasAsync(CancellationToken cancellationToken = default)
    {
        var citas = await _citaRepository.ObtenerFuturasAsync(_reloj.Ahora, cancellationToken);
        return _mapper.Map<List<CitaDto>>(citas);
    }

    public async Task<List<CitaDto>> ObtenerHistorialPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        var citas = await _citaRepository.ObtenerPorMascotaAsync(mascotaId, cancellationToken);
        return _mapper.Map<List<CitaDto>>(citas);
    }

    public async Task<Respuesta<CitaDto>> CrearCitaAsync(CitaDto cita, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<CitaDto>();
        var citaEntity = MapearYLimpiar(cita);
        citaEntity.Id = 0; // El Id lo genera la BD (IDENTITY); se ignora si el cliente envia uno

        var error = await ValidarAsync(citaEntity, cancellationToken);
        if (error is not null)
        {
            return respuesta.Error(error.Value.Mensaje, error.Value.Codigo);
        }

        try
        {
            if (!await _citaRepository.CreateAsync(citaEntity, cancellationToken))
            {
                return respuesta.Error("No se pudo agendar la cita.", CodigosRespuesta.ErrorInterno);
            }
        }
        catch (DbUpdateException)
        {
            // Respaldo: si dos usuarios agendan al mismo tiempo, el indice unico de la BD rechaza la segunda cita.
            // Cualquier otro error de BD no se disfraza de duplicado: sigue al middleware global (500)
            if (!await EsCitaDuplicadaAsync(citaEntity, cancellationToken))
            {
                throw;
            }

            return respuesta.Error(MensajeCitaDuplicada, CodigosRespuesta.Conflicto);
        }

        respuesta.Mensaje = "Cita agendada correctamente.";
        respuesta.Dato = _mapper.Map<CitaDto>(citaEntity);
        return respuesta;
    }

    public async Task<Respuesta<CitaDto>> ActualizarCitaAsync(CitaDto cita, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<CitaDto>();
        var citaEntity = MapearYLimpiar(cita);

        if (await _citaRepository.GetByIdAsync(cita.Id, cancellationToken) is null)
        {
            return respuesta.Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado);
        }

        var error = await ValidarAsync(citaEntity, cancellationToken);
        if (error is not null)
        {
            return respuesta.Error(error.Value.Mensaje, error.Value.Codigo);
        }

        bool huboCambios;
        try
        {
            // UpdateAsync retorna false si no hubo cambios; como ya se verifico que existe, no es un error
            huboCambios = await _citaRepository.UpdateAsync(citaEntity, cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (!await EsCitaDuplicadaAsync(citaEntity, cancellationToken))
            {
                throw;
            }

            return respuesta.Error(MensajeCitaDuplicada, CodigosRespuesta.Conflicto);
        }

        respuesta.Mensaje = huboCambios ? "Cita actualizada correctamente." : "No se detectaron cambios.";
        respuesta.Dato = _mapper.Map<CitaDto>(citaEntity);
        return respuesta;
    }

    public async Task<Respuesta<CitaDto>> EliminarCitaAsync(int id, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<CitaDto>();

        if (!await _citaRepository.DeleteAsync(id, cancellationToken))
        {
            return respuesta.Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado);
        }

        respuesta.Mensaje = "Cita eliminada correctamente.";
        return respuesta;
    }

    /// <summary>
    /// Valida las reglas de negocio de la cita: fecha futura, mascota existente y que no este duplicada.
    /// </summary>
    /// <param name="cita">Cita a validar; si es una edicion, su Id se excluye de la busqueda de duplicados.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Mensaje y codigo del primer error encontrado, o null si es valida.</returns>
    private async Task<(string Mensaje, int Codigo)?> ValidarAsync(Cita cita, CancellationToken cancellationToken)
    {
        if (!cita.ValidarReglaNegocioFechaFutura(_reloj.Ahora))
        {
            return ("La cita debe agendarse en una fecha y hora futura.", CodigosRespuesta.SolicitudInvalida);
        }

        if (await _mascotaRepository.GetByIdAsync(cita.FkMascota, cancellationToken) is null)
        {
            return ("La mascota seleccionada no existe.", CodigosRespuesta.SolicitudInvalida);
        }

        // Regla de negocio: una mascota no puede tener dos citas en la misma fecha y hora
        if (await _citaRepository.ExisteCitaAsync(cita.FkMascota, cita.FechaHora, cita.Id, cancellationToken))
        {
            return (MensajeCitaDuplicada, CodigosRespuesta.Conflicto);
        }

        return null;
    }

    /// <summary>
    /// Despues de un error al guardar, confirma si fue porque ya existe otra cita de la mascota a esa hora.
    /// </summary>
    /// <param name="cita">Cita que se intento guardar.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>true si el error se debio a una cita duplicada.</returns>
    private Task<bool> EsCitaDuplicadaAsync(Cita cita, CancellationToken cancellationToken)
    {
        return _citaRepository.ExisteCitaAsync(cita.FkMascota, cita.FechaHora, cita.Id, cancellationToken);
    }

    /// <summary>
    /// Convierte el DTO a entidad, limpia el motivo y quita segundos y milisegundos de la fecha,
    /// para que "10:00:00" y "10:00:35" se consideren la misma hora al detectar duplicados.
    /// Si la fecha llega con zona horaria ("Z" o "-06:00") se pasa a la hora local del servidor,
    /// que es la misma con la que se comparan las citas futuras.
    /// </summary>
    /// <param name="cita">DTO recibido.</param>
    /// <returns>Entidad lista para validar y guardar.</returns>
    private Cita MapearYLimpiar(CitaDto cita)
    {
        var citaEntity = _mapper.Map<Cita>(cita);
        citaEntity.Motivo = citaEntity.Motivo.Trim();

        var fecha = citaEntity.FechaHora.Kind == DateTimeKind.Utc ? citaEntity.FechaHora.ToLocalTime() : citaEntity.FechaHora;
        citaEntity.FechaHora = new DateTime(fecha.Year, fecha.Month, fecha.Day, fecha.Hour, fecha.Minute, 0, DateTimeKind.Unspecified);
        return citaEntity;
    }
}
