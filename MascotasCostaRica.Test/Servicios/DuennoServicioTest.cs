using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;
using Moq;

namespace MascotasCostaRica.Test.Servicios
{
    public class DuennoServicioTest
    {
        // xUnit crea una instancia nueva de la clase por cada prueba, asi cada prueba tiene sus propios mocks
        private readonly Mock<IDuennoRepository> _repositorioMock = new();
        private readonly DuennoServicio _servicio;

        public DuennoServicioTest()
        {
            _servicio = new DuennoServicio(_repositorioMock.Object, MapperFactory.Crear());
        }

        private static DuennoDto CrearDuennoDto(string telefono = "88887777") => new()
        {
            Id = 1,
            Nombre = "  Ana Mora  ",
            Telefono = telefono
        };

        private void ConfigurarExiste(int id = 1) =>
            _repositorioMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Duenno { Id = id, Nombre = "Ana", Telefono = "88887777" });

        // ---------- Consultas ----------

        [Fact]
        public async Task ObtenerDuennos_RetornaListaOrdenadaPorNombre()
        {
            // Arrange
            _repositorioMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(
            [
                new Duenno { Id = 1, Nombre = "Luis", Telefono = "11112222" },
                new Duenno { Id = 2, Nombre = "Ana", Telefono = "33334444" }
            ]);

            // Act
            var resultado = await _servicio.ObtenerDuennosAsync();

            // Assert
            Assert.Equal(["Ana", "Luis"], resultado.Select(d => d.Nombre));
        }

        [Fact]
        public async Task ObtenerDuennoPorId_NoExiste_RetornaNull()
        {
            // Act
            var resultado = await _servicio.ObtenerDuennoPorIdAsync(99);

            // Assert
            Assert.Null(resultado);
        }

        // ---------- Crear ----------

        [Fact]
        public async Task CrearDuenno_DatosValidos_GuardaConTextosLimpios()
        {
            // Arrange
            _repositorioMock.Setup(r => r.CreateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.CrearDuennoAsync(CrearDuennoDto());

            // Assert
            Assert.True(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.Correcto, resultado.Codigo);
            _repositorioMock.Verify(r => r.CreateAsync(
                It.Is<Duenno>(d => d.Nombre == "Ana Mora" && d.Telefono == "88887777"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData("1234")]
        [InlineData("8888-7777")]
        public async Task CrearDuenno_TelefonoInvalido_RetornaError400SinGuardar(string telefono)
        {
            // Act
            var resultado = await _servicio.CrearDuennoAsync(CrearDuennoDto(telefono));

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.SolicitudInvalida, resultado.Codigo);
            _repositorioMock.Verify(r => r.CreateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CrearDuenno_ConId_IgnoraElIdEnviado()
        {
            // Arrange: el Id lo genera la BD; si se enviara al INSERT, SQL Server rechazaria el IDENTITY
            _repositorioMock.Setup(r => r.CreateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            var duenno = CrearDuennoDto();
            duenno.Id = 999;

            // Act
            var resultado = await _servicio.CrearDuennoAsync(duenno);

            // Assert
            Assert.True(resultado.EsCorrecto);
            _repositorioMock.Verify(r => r.CreateAsync(It.Is<Duenno>(d => d.Id == 0), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CrearDuenno_RepositorioFalla_RetornaError500()
        {
            // Arrange
            _repositorioMock.Setup(r => r.CreateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

            // Act
            var resultado = await _servicio.CrearDuennoAsync(CrearDuennoDto());

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.ErrorInterno, resultado.Codigo);
        }

        // ---------- Actualizar ----------

        [Fact]
        public async Task ActualizarDuenno_Existe_RetornaCorrecto()
        {
            // Arrange
            ConfigurarExiste();
            _repositorioMock.Setup(r => r.UpdateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.ActualizarDuennoAsync(CrearDuennoDto());

            // Assert
            Assert.True(resultado.EsCorrecto);
            Assert.Equal("Dueño actualizado correctamente.", resultado.Mensaje);
        }

        [Fact]
        public async Task ActualizarDuenno_SinCambios_RetornaCorrectoConMensaje()
        {
            // Arrange
            ConfigurarExiste();
            _repositorioMock.Setup(r => r.UpdateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

            // Act
            var resultado = await _servicio.ActualizarDuennoAsync(CrearDuennoDto());

            // Assert
            Assert.True(resultado.EsCorrecto);
            Assert.Equal("No se detectaron cambios.", resultado.Mensaje);
        }

        [Fact]
        public async Task ActualizarDuenno_NoExiste_RetornaError404()
        {
            // Act
            var resultado = await _servicio.ActualizarDuennoAsync(CrearDuennoDto());

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.NoEncontrado, resultado.Codigo);
            _repositorioMock.Verify(r => r.UpdateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ActualizarDuenno_TelefonoInvalido_RetornaError400()
        {
            // Arrange
            ConfigurarExiste();

            // Act
            var resultado = await _servicio.ActualizarDuennoAsync(CrearDuennoDto("123"));

            // Assert
            Assert.Equal(CodigosRespuesta.SolicitudInvalida, resultado.Codigo);
            _repositorioMock.Verify(r => r.UpdateAsync(It.IsAny<Duenno>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        // ---------- Eliminar ----------

        [Fact]
        public async Task EliminarDuenno_SinMascotas_Elimina()
        {
            // Arrange
            ConfigurarExiste();
            _repositorioMock.Setup(r => r.TieneMascotasAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(false);
            _repositorioMock.Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.EliminarDuennoAsync(1);

            // Assert
            Assert.True(resultado.EsCorrecto);
            _repositorioMock.Verify(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task EliminarDuenno_ConMascotas_RetornaError409SinEliminar()
        {
            // Arrange
            ConfigurarExiste();
            _repositorioMock.Setup(r => r.TieneMascotasAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.EliminarDuennoAsync(1);

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.Conflicto, resultado.Codigo);
            Assert.Equal("No se puede eliminar el dueño porque tiene mascotas registradas.", resultado.Mensaje);
            _repositorioMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task EliminarDuenno_NoExiste_RetornaError404()
        {
            // Act
            var resultado = await _servicio.EliminarDuennoAsync(99);

            // Assert
            Assert.Equal(CodigosRespuesta.NoEncontrado, resultado.Codigo);
        }
    }
}
