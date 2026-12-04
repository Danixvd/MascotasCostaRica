using AutoMapper;
using MascotasCostaRica.Application.Mapping;
using Microsoft.Extensions.Logging.Abstractions;

namespace MascotasCostaRica.Test.Servicios
{
    // Crea el mapper real con el perfil de la aplicacion, asi las pruebas tambien validan el mapeo en lugar de simularlo
    public static class MapperFactory
    {
        /// <summary>
        /// Construye la configuracion de AutoMapper con el perfil MapeoClases.
        /// </summary>
        /// <returns>Configuracion lista para crear el mapper o validarla.</returns>
        public static MapperConfiguration CrearConfiguracion()
        {
            return new MapperConfiguration(cfg => cfg.AddProfile<MapeoClases>(), NullLoggerFactory.Instance);
        }

        /// <summary>
        /// Construye un IMapper configurado con el perfil MapeoClases.
        /// </summary>
        /// <returns>Instancia de IMapper lista para usar en las pruebas.</returns>
        public static IMapper Crear() => CrearConfiguracion().CreateMapper();
    }
}
