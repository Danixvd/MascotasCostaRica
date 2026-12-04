using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Test.Servicios
{
    public class MapeoClasesTest
    {
        [Fact]
        public void Configuracion_EsValida()
        {
            // Falla si alguna propiedad de destino queda sin mapear ni ignorar
            MapperFactory.CrearConfiguracion().AssertConfigurationIsValid();
        }

        [Fact]
        public void Cita_ACitaDto_IncluyeMascotaYDuenno()
        {
            // Arrange
            var cita = new Cita
            {
                Id = 1, FkMascota = 2, Motivo = "Vacuna", FechaHora = new DateTime(2030, 1, 1, 9, 0, 0),
                FkMascotaNavigation = new Mascota
                {
                    Id = 2, Nombre = "Luna", Especie = "Gato", FkDuenno = 3,
                    FkDuennoNavigation = new Duenno { Id = 3, Nombre = "Ana", Telefono = "88887777" }
                }
            };

            // Act
            var dto = MapperFactory.Crear().Map<CitaDto>(cita);

            // Assert
            Assert.Equal("Luna", dto.Mascota!.Nombre);
            Assert.Equal("Ana", dto.Mascota.Duenno!.Nombre);
        }
    }
}
