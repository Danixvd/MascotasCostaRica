using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace MascotasCostaRica.Test.Servicios
{
    public class CitaServicioTest
    {
        // Fecha fija: el reloj simulado siempre devuelve este momento
        private static readonly DateTime Ahora = new(2030, 1, 10, 12, 0, 0);

        private readonly Mock<ICitaRepository> _citaRepositorioMock = new();
        private readonly Mock<IMascotaRepository> _mascotaRepositorioMock = new();
        private readonly Mock<IReloj> _relojMock = new();
        private readonly CitaServicio _servicio;

        public CitaServicioTest()
        {
            _relojMock.Setup(r => r.Ahora).Returns(Ahora);
            _servicio = new CitaServicio(_citaRepositorioMock.Object, _mascotaRepositorioMock.Object, MapperFactory.Crear(), _relojMock.Object);

            // Por defecto la mascota 2 existe
            _mascotaRepositorioMock.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Mascota { Id = 2, Nombre = "Luna", Especie = "Gato", FkDuenno = 5 });
        }

        private static CitaDto CrearCitaDto(DateTime? fechaHora = null, int id = 0) => new()
        {
            Id = id,
            FkMascota = 2,
            FechaHora = fechaHora ?? Ahora.AddDays(1),
            Motivo = " Vacuna anual "
        };

        private void ConfigurarCitaExiste(int id) =>
            _citaRepositorioMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Cita { Id = id, FkMascota = 2, FechaHora = Ahora.AddDays(1), Motivo = "Vacuna" });

        // ---------- Consultas ----------

        [Fact]
        public async Task ObtenerCitasFuturas_UsaLaFechaDelReloj()
        {
            // Arrange
            _citaRepositorioMock.Setup(r => r.ObtenerFuturasAsync(Ahora, It.IsAny<CancellationToken>())).ReturnsAsync([]);

            // Act
            await _servicio.ObtenerCitasFuturasAsync();

            // Assert
            _citaRepositorioMock.Verify(r => r.ObtenerFuturasAsync(Ahora, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ObtenerHistorialPorMascota_RetornaLasCitasDelRepositorio()
        {
            // Arrange
            _citaRepositorioMock.Setup(r => r.ObtenerPorMascotaAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(
            [
                new Cita { Id = 1, FkMascota = 2, FechaHora = Ahora.AddDays(-5), Motivo = "Control" },
                new Cita { Id = 2, FkMascota = 2, FechaHora = Ahora.AddDays(-30), Motivo = "Vacuna" }
            ]);

            // Act
            var resultado = await _servicio.ObtenerHistorialPorMascotaAsync(2);

            // Assert
            Assert.Equal(["Control", "Vacuna"], resultado.Select(c => c.Motivo));
        }

        // ---------- Crear ----------

        [Fact]
        public async Task CrearCita_DatosValidos_GuardaSinSegundosYConMotivoLimpio()
        {
            // Arrange
            var fechaConSegundos = new DateTime(2030, 1, 11, 9, 30, 45, 123);
            _citaRepositorioMock.Setup(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.CrearCitaAsync(CrearCitaDto(fechaConSegundos));

            // Assert
            Assert.True(resultado.EsCorrecto);
            _citaRepositorioMock.Verify(r => r.CreateAsync(
                It.Is<Cita>(c => c.FechaHora == new DateTime(2030, 1, 11, 9, 30, 0) && c.Motivo == "Vacuna anual"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(0)]     // ahora mismo
        [InlineData(-60)]   // hace una hora
        public async Task CrearCita_FechaNoFutura_RetornaError400SinGuardar(int minutos)
        {
            // Act
            var resultado = await _servicio.CrearCitaAsync(CrearCitaDto(Ahora.AddMinutes(minutos)));

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.SolicitudInvalida, resultado.Codigo);
            Assert.Equal("La cita debe agendarse en una fecha y hora futura.", resultado.Mensaje);
            _citaRepositorioMock.Verify(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CrearCita_MascotaNoExiste_RetornaError400SinGuardar()
        {
            // Arrange
            var cita = CrearCitaDto();
            cita.FkMascota = 99;

            // Act
            var resultado = await _servicio.CrearCitaAsync(cita);

            // Assert
            Assert.Equal("La mascota seleccionada no existe.", resultado.Mensaje);
            _citaRepositorioMock.Verify(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CrearCita_Duplicada_RetornaError409SinGuardar()
        {
            // Arrange
            _citaRepositorioMock.Setup(r => r.ExisteCitaAsync(2, It.IsAny<DateTime>(), 0, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.CrearCitaAsync(CrearCitaDto());

            // Assert
            Assert.False(resultado.EsCorrecto);
            Assert.Equal(CodigosRespuesta.Conflicto, resultado.Codigo);
            Assert.Equal("La mascota ya tiene una cita agendada en esa misma fecha y hora.", resultado.Mensaje);
            _citaRepositorioMock.Verify(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CrearCita_LaBaseDeDatosRechazaDuplicado_RetornaError409()
        {
            // Arrange: simula dos usuarios agendando al mismo tiempo; la validacion pasa (aun no existe),
            // otro usuario guarda primero y el indice unico rechaza esta cita (ahora si existe)
            _citaRepositorioMock.SetupSequence(r => r.ExisteCitaAsync(2, It.IsAny<DateTime>(), 0, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false)
                .ReturnsAsync(true);
            _citaRepositorioMock.Setup(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Indice unico"));

            // Act
            var resultado = await _servicio.CrearCitaAsync(CrearCitaDto());

            // Assert
            Assert.Equal(CodigosRespuesta.Conflicto, resultado.Codigo);
        }

        [Fact]
        public async Task CrearCita_ErrorDeBaseDeDatosQueNoEsDuplicado_NoSeReportaComoDuplicado()
        {
            // Arrange: la BD falla por otra razon y no existe otra cita a esa hora
            _citaRepositorioMock.Setup(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("Otro error"));

            // Act y Assert: la excepcion sigue hacia el middleware global (500), no se disfraza de 409
            await Assert.ThrowsAsync<DbUpdateException>(() => _servicio.CrearCitaAsync(CrearCitaDto()));
        }

        [Fact]
        public async Task CrearCita_ConId_IgnoraElIdEnviado()
        {
            // Arrange
            _citaRepositorioMock.Setup(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.CrearCitaAsync(CrearCitaDto(id: 999));

            // Assert: se guarda con Id = 0 y la busqueda de duplicados no excluye ninguna cita
            Assert.True(resultado.EsCorrecto);
            _citaRepositorioMock.Verify(r => r.ExisteCitaAsync(2, It.IsAny<DateTime>(), 0, It.IsAny<CancellationToken>()), Times.Once);
            _citaRepositorioMock.Verify(r => r.CreateAsync(It.Is<Cita>(c => c.Id == 0), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CrearCita_FechaEnUtc_SeGuardaEnHoraLocal()
        {
            // Arrange: "2030-01-11T15:00:00Z" llega con Kind = Utc
            var fechaUtc = new DateTime(2030, 1, 11, 15, 0, 0, DateTimeKind.Utc);
            var esperada = fechaUtc.ToLocalTime();
            _citaRepositorioMock.Setup(r => r.CreateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            await _servicio.CrearCitaAsync(CrearCitaDto(fechaUtc));

            // Assert
            _citaRepositorioMock.Verify(r => r.CreateAsync(
                It.Is<Cita>(c => c.FechaHora == esperada && c.FechaHora.Kind == DateTimeKind.Unspecified),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------- Actualizar ----------

        [Fact]
        public async Task ActualizarCita_ExcluyeLaMismaCitaAlBuscarDuplicados()
        {
            // Arrange
            ConfigurarCitaExiste(7);
            _citaRepositorioMock.Setup(r => r.UpdateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.ActualizarCitaAsync(CrearCitaDto(id: 7));

            // Assert
            Assert.True(resultado.EsCorrecto);
            _citaRepositorioMock.Verify(r => r.ExisteCitaAsync(2, It.IsAny<DateTime>(), 7, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ActualizarCita_ChocaConOtraCita_RetornaError409SinGuardar()
        {
            // Arrange
            ConfigurarCitaExiste(7);
            _citaRepositorioMock.Setup(r => r.ExisteCitaAsync(2, It.IsAny<DateTime>(), 7, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            // Act
            var resultado = await _servicio.ActualizarCitaAsync(CrearCitaDto(id: 7));

            // Assert
            Assert.Equal(CodigosRespuesta.Conflicto, resultado.Codigo);
            _citaRepositorioMock.Verify(r => r.UpdateAsync(It.IsAny<Cita>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ActualizarCita_NoExiste_RetornaError404()
        {
            // Act
            var resultado = await _servicio.ActualizarCitaAsync(CrearCitaDto(id: 99));

            // Assert
            Assert.Equal(CodigosRespuesta.NoEncontrado, resultado.Codigo);
        }

        // ---------- Eliminar ----------

        [Fact]
        public async Task EliminarCita_NoExiste_RetornaError404()
        {
            // Act
            var resultado = await _servicio.EliminarCitaAsync(99);

            // Assert
            Assert.Equal(CodigosRespuesta.NoEncontrado, resultado.Codigo);
        }
    }
}
