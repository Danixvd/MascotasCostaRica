using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.Application.Services;

public class MascotaServicio : IMascotaServicio
{
    private const string MensajeNoExiste = "La mascota no existe.";

    private readonly IMascotaRepository _mascotaRepository;
    private readonly IDuennoRepository _duennoRepository;
    private readonly IMapper _mapper;

    public MascotaServicio(IMascotaRepository mascotaRepository, IDuennoRepository duennoRepository, IMapper mapper)
    {
        _mascotaRepository = mascotaRepository;
        _duennoRepository = duennoRepository;
        _mapper = mapper;
    }

    public async Task<List<MascotaDto>> ObtenerMascotasAsync(CancellationToken cancellationToken = default)
    {
        var mascotas = await _mascotaRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<MascotaDto>>(mascotas.OrderBy(m => m.Nombre));
    }

    public async Task<MascotaDto?> ObtenerMascotaPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdAsync(id, cancellationToken);
        return _mapper.Map<MascotaDto?>(mascota);
    }

    public async Task<List<MascotaDto>> ObtenerMascotasPorDuennoAsync(int duennoId, CancellationToken cancellationToken = default)
    {
        var mascotas = await _mascotaRepository.ObtenerPorDuennoAsync(duennoId, cancellationToken);
        return _mapper.Map<List<MascotaDto>>(mascotas);
    }

    public async Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<MascotaDto>();
        var mascotaEntity = MapearYLimpiar(mascota);
        mascotaEntity.Id = 0; // El Id lo genera la BD (IDENTITY); se ignora si el cliente envia uno

        var error = await ValidarAsync(mascotaEntity, cancellationToken);
        if (error is not null)
        {
            return respuesta.Error(error, CodigosRespuesta.SolicitudInvalida);
        }

        if (!await _mascotaRepository.CreateAsync(mascotaEntity, cancellationToken))
        {
            return respuesta.Error("No se pudo registrar la mascota.", CodigosRespuesta.ErrorInterno);
        }

        respuesta.Mensaje = "Mascota registrada correctamente.";
        respuesta.Dato = _mapper.Map<MascotaDto>(mascotaEntity);
        return respuesta;
    }

    public async Task<Respuesta<MascotaDto>> ActualizarMascotaAsync(MascotaDto mascota, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<MascotaDto>();
        var mascotaEntity = MapearYLimpiar(mascota);

        if (await _mascotaRepository.GetByIdAsync(mascota.Id, cancellationToken) is null)
        {
            return respuesta.Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado);
        }

        var error = await ValidarAsync(mascotaEntity, cancellationToken);
        if (error is not null)
        {
            return respuesta.Error(error, CodigosRespuesta.SolicitudInvalida);
        }

        // UpdateAsync retorna false si no hubo cambios; como ya se verifico que existe, no es un error
        var huboCambios = await _mascotaRepository.UpdateAsync(mascotaEntity, cancellationToken);

        respuesta.Mensaje = huboCambios ? "Mascota actualizada correctamente." : "No se detectaron cambios.";
        respuesta.Dato = _mapper.Map<MascotaDto>(mascotaEntity);
        return respuesta;
    }

    public async Task<Respuesta<MascotaDto>> EliminarMascotaAsync(int id, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<MascotaDto>();

        // Al eliminar la mascota, la BD elimina en cascada su historial de citas
        if (!await _mascotaRepository.DeleteAsync(id, cancellationToken))
        {
            return respuesta.Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado);
        }

        respuesta.Mensaje = "Mascota eliminada correctamente.";
        return respuesta;
    }

    /// <summary>
    /// Valida las reglas de negocio de la mascota: edad dentro del rango permitido y dueño existente.
    /// </summary>
    /// <param name="mascota">Mascota a validar.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Mensaje del primer error encontrado, o null si es valida.</returns>
    private async Task<string?> ValidarAsync(Mascota mascota, CancellationToken cancellationToken)
    {
        if (!mascota.ValidarReglaNegocioEdad())
        {
            return $"La edad de la mascota debe estar entre {Mascota.EdadMinima} y {Mascota.EdadMaxima} años.";
        }

        if (await _duennoRepository.GetByIdAsync(mascota.FkDuenno, cancellationToken) is null)
        {
            return "El dueño seleccionado no existe.";
        }

        return null;
    }

    /// <summary>
    /// Convierte el DTO a entidad quitando espacios sobrantes de los textos.
    /// </summary>
    /// <param name="mascota">DTO recibido.</param>
    /// <returns>Entidad lista para validar y guardar.</returns>
    private Mascota MapearYLimpiar(MascotaDto mascota)
    {
        var mascotaEntity = _mapper.Map<Mascota>(mascota);
        mascotaEntity.Nombre = mascotaEntity.Nombre.Trim();
        mascotaEntity.Especie = mascotaEntity.Especie.Trim();
        return mascotaEntity;
    }
}
