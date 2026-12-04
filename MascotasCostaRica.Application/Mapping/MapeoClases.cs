using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Application.Mapping;

public class MapeoClases : Profile
{
    public MapeoClases()
    {
        // Entidad -> DTO: las navegaciones se exponen como objetos DTO para mostrarlos en las vistas
        CreateMap<Duenno, DuennoDto>();

        CreateMap<Mascota, MascotaDto>()
            .ForMember(destino => destino.Duenno,
                opciones => opciones.MapFrom(origen => origen.FkDuennoNavigation));

        CreateMap<Cita, CitaDto>()
            .ForMember(destino => destino.Mascota,
                opciones => opciones.MapFrom(origen => origen.FkMascotaNavigation));

        // DTO -> Entidad: las navegaciones, colecciones y FechaCreacion (la llena la BD) no vienen del usuario
        CreateMap<DuennoDto, Duenno>()
            .ForMember(destino => destino.Mascotas, opciones => opciones.Ignore())
            .ForMember(destino => destino.FechaCreacion, opciones => opciones.Ignore());

        CreateMap<MascotaDto, Mascota>()
            .ForMember(destino => destino.FkDuennoNavigation, opciones => opciones.Ignore())
            .ForMember(destino => destino.Citas, opciones => opciones.Ignore())
            .ForMember(destino => destino.FechaCreacion, opciones => opciones.Ignore());

        CreateMap<CitaDto, Cita>()
            .ForMember(destino => destino.FkMascotaNavigation, opciones => opciones.Ignore())
            .ForMember(destino => destino.FechaCreacion, opciones => opciones.Ignore());
    }
}
