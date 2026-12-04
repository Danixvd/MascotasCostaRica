using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;
using Moq;

namespace MascotasCostaRica.Test.Servicios
{
    public class MascotaServicioTest
    {
        private readonly Mock<IMascotaRepository> _mascotaRepositorioMock = new();
        private readonly Mock<IDuennoRepository> _duennoRepositorioMock = new();
        private readonly MascotaServicio _servicio;

        public MascotaServicioTest()
        {
            _servicio = new MascotaServicio(_mascotaRepositorioMock.Object, _duennoRepositorioMock.Object, MapperFactory.Crear());

            // Por defecto el dueño 5 existe
            _duennoRepositorioMock.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Duenno { Id = 5, Nombre = "Ana", Telefono = "88887777" });
        }

        private static MascotaDto CrearMascotaDto(int edad = 3, int fkDuenno = 5) => new()
        {
            Id = 1,
            Nombre = " Luna ",
            Especie = " Gato ",
            Edad = edad,
            FkDuenno = fkDuenno
        };

        private void ConfigurarMascotaExiste() =>
            _mascotaRepositorioMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mascota { Id = 1, Nombre = "Luna", Especie = "Gato", FkDuenno = 5 });

        // ---------- Consultas ----------

        [Fact]
        public async Task ObtenerMascotasPorDuenno_MapeaElDuenno()
        {
            // Arrange
            var duenno = new Duenno { Id = 5, Nombre = "Ana", Telefono = "88887777" };
            _mascotaRepositorioMock.Setup(r => r.ObtenerPorDuennoAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(
            [
                new Mascota { Id = 1, Nombre = "Luna", Especie = "Gato", FkDuenno = 5, FkDuennoNavigation = duenno }
            ]);

            // Act
            var resultado = await _servicio.ObtenerMascotasPorDuennoAsync(5);

            // Assert
            var mascota = Assert.Single(resultado);
            Assert.Equal("Ana", mascota.Duenno!.Nombre);
        }

        // ---------- Crear ----------

        [Theory]
        [InlineData(0)]
        [InlineData(12)]
        public async Task CrearMascota_DatosValidos_GuardaConTextosLimpios(int edad)
        {
            // Arrange
            _mascotaRepositorioMock.Setup(r => r.CreateAsync(It.IsAny<Mascota>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.CrearMascotaAsync(CrearMascotaDto(edad));

            // Assert
            Assert.True(resultado.EsCorrecto);
            _mascotaRepositorioMock.Verify(r => r.CreateAsync(
                It.Is<Mascota>(m => m.Nombre == "Luna" && m.Especie == "Gato" && m.Edad == edad && m.FkDuenno == 5),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(151)]
        public async Task CrearMascota_EdadFueraDelRango_RetornaError400SinGuardar(int edad)
        {
            // Act
            var resultado = await _servicio.CrearMascotaAsync(CrearMascotaDto(edad));

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.SolicitudInvalida, resultado.Codigo);
            Assert.Equal("La edad de la mascota debe estar entre 0 y 150 años.", resultado.Mensaje);
            _mascotaRepositorioMock.Verify(r => r.CreateAsync(It.IsAny<Mascota>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CrearMascota_ConId_IgnoraElIdEnviado()
        {
            // Arrange: CrearMascotaDto trae Id = 1; la mascota nueva debe llegar al repositorio con Id = 0
            _mascotaRepositorioMock.Setup(r => r.CreateAsync(It.IsAny<Mascota>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.CrearMascotaAsync(CrearMascotaDto());

            // Assert
            Assert.True(resultado.EsCorrecto);
            _mascotaRepositorioMock.Verify(r => r.CreateAsync(It.Is<Mascota>(m => m.Id == 0), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CrearMascota_DuennoNoExiste_RetornaError400SinGuardar()
        {
            // Act
            var resultado = await _servicio.CrearMascotaAsync(CrearMascotaDto(fkDuenno: 99));

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal("El dueño seleccionado no existe.", resultado.Mensaje);
            _mascotaRepositorioMock.Verify(r => r.CreateAsync(It.IsAny<Mascota>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        // ---------- Actualizar ----------

        [Fact]
        public async Task ActualizarMascota_Existe_RetornaCorrecto()
        {
            // Arrange
            ConfigurarMascotaExiste();
            _mascotaRepositorioMock.Setup(r => r.UpdateAsync(It.IsAny<Mascota>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.ActualizarMascotaAsync(CrearMascotaDto());

            // Assert
            Assert.True(resultado.EsCorrecto);
            Assert.Equal("Mascota actualizada correctamente.", resultado.Mensaje);
        }

        [Fact]
        public async Task ActualizarMascota_NoExiste_RetornaError404()
        {
            // Act
            var resultado = await _servicio.ActualizarMascotaAsync(CrearMascotaDto());

            // Assert
            Assert.Equal(CodigosRespuesta.NoEncontrado, resultado.Codigo);
        }

        [Fact]
        public async Task ActualizarMascota_EdadNegativa_RetornaError400SinGuardar()
        {
            // Arrange
            ConfigurarMascotaExiste();

            // Act
            var resultado = await _servicio.ActualizarMascotaAsync(CrearMascotaDto(edad: -3));

            // Assert
            Assert.Equal(CodigosRespuesta.SolicitudInvalida, resultado.Codigo);
            _mascotaRepositorioMock.Verify(r => r.UpdateAsync(It.IsAny<Mascota>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        // ---------- Eliminar ----------

        [Fact]
        public async Task EliminarMascota_Existe_RetornaCorrecto()
        {
            // Arrange
            _mascotaRepositorioMock.Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.EliminarMascotaAsync(1);

            // Assert
            Assert.True(resultado.EsCorrecto);
        }

        [Fact]
        public async Task EliminarMascota_NoExiste_RetornaError404()
        {
            // Act
            var resultado = await _servicio.EliminarMascotaAsync(99);

            // Assert
            Assert.Equal(CodigosRespuesta.NoEncontrado, resultado.Codigo);
        }
    }
}
