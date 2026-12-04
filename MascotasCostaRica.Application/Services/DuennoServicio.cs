using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.Application.Services;

// PRINCIPIO SOLID: inversion de dependencias. Se inyecta la interfaz IDuennoRepository y no la clase concreta
public class DuennoServicio : IDuennoServicio
{
    private const string MensajeNoExiste = "El dueño no existe.";

    private readonly IDuennoRepository _duennoRepository;
    private readonly IMapper _mapper;

    public DuennoServicio(IDuennoRepository duennoRepository, IMapper mapper)
    {
        _duennoRepository = duennoRepository;
        _mapper = mapper;
    }

    public async Task<List<DuennoDto>> ObtenerDuennosAsync(CancellationToken cancellationToken = default)
    {
        var duennos = await _duennoRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<DuennoDto>>(duennos.OrderBy(d => d.Nombre));
    }

    public async Task<DuennoDto?> ObtenerDuennoPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var duenno = await _duennoRepository.GetByIdAsync(id, cancellationToken);
        return _mapper.Map<DuennoDto?>(duenno);
    }

    public async Task<Respuesta<DuennoDto>> CrearDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<DuennoDto>();
        var duennoEntity = MapearYLimpiar(duenno);
        duennoEntity.Id = 0; // El Id lo genera la BD (IDENTITY); se ignora si el cliente envia uno

        if (!duennoEntity.ValidarReglaNegocioTelefono())
        {
            return respuesta.Error("El teléfono debe tener exactamente 8 dígitos.", CodigosRespuesta.SolicitudInvalida);
        }

        if (!await _duennoRepository.CreateAsync(duennoEntity, cancellationToken))
        {
            return respuesta.Error("No se pudo crear el dueño.", CodigosRespuesta.ErrorInterno);
        }

        respuesta.Mensaje = "Dueño registrado correctamente.";
        respuesta.Dato = _mapper.Map<DuennoDto>(duennoEntity);
        return respuesta;
    }

    public async Task<Respuesta<DuennoDto>> ActualizarDuennoAsync(DuennoDto duenno, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<DuennoDto>();
        var duennoEntity = MapearYLimpiar(duenno);

        if (!duennoEntity.ValidarReglaNegocioTelefono())
        {
            return respuesta.Error("El teléfono debe tener exactamente 8 dígitos.", CodigosRespuesta.SolicitudInvalida);
        }

        if (await _duennoRepository.GetByIdAsync(duenno.Id, cancellationToken) is null)
        {
            return respuesta.Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado);
        }

        // UpdateAsync retorna false si no hubo cambios; como ya se verifico que existe, no es un error
        var huboCambios = await _duennoRepository.UpdateAsync(duennoEntity, cancellationToken);

        respuesta.Mensaje = huboCambios ? "Dueño actualizado correctamente." : "No se detectaron cambios.";
        respuesta.Dato = _mapper.Map<DuennoDto>(duennoEntity);
        return respuesta;
    }

    public async Task<Respuesta<DuennoDto>> EliminarDuennoAsync(int id, CancellationToken cancellationToken = default)
    {
        var respuesta = new Respuesta<DuennoDto>();

        if (await _duennoRepository.GetByIdAsync(id, cancellationToken) is null)
        {
            return respuesta.Error(MensajeNoExiste, CodigosRespuesta.NoEncontrado);
        }

        // Regla de negocio: solo se puede eliminar un dueño que ya no tiene mascotas registradas
        if (await _duennoRepository.TieneMascotasAsync(id, cancellationToken))
        {
            return respuesta.Error("No se puede eliminar el dueño porque tiene mascotas registradas.", CodigosRespuesta.Conflicto);
        }

        if (!await _duennoRepository.DeleteAsync(id, cancellationToken))
        {
            return respuesta.Error("No se pudo eliminar el dueño.", CodigosRespuesta.ErrorInterno);
        }

        respuesta.Mensaje = "Dueño eliminado correctamente.";
        return respuesta;
    }

    /// <summary>
    /// Convierte el DTO a entidad quitando espacios sobrantes de los textos.
    /// </summary>
    /// <param name="duenno">DTO recibido.</param>
    /// <returns>Entidad lista para validar y guardar.</returns>
    private Duenno MapearYLimpiar(DuennoDto duenno)
    {
        var duennoEntity = _mapper.Map<Duenno>(duenno);
        duennoEntity.Nombre = duennoEntity.Nombre.Trim();
        duennoEntity.Telefono = duennoEntity.Telefono.Trim();
        return duennoEntity;
    }
}
