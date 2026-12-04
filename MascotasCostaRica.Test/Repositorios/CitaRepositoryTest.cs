using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Test.Repositorios
{
    public class CitaRepositoryTest : BaseRepositorioTest
    {
        // Fecha fija para que las pruebas no dependan del reloj del sistema
        private static readonly DateTime FechaActual = new(2030, 1, 10, 12, 0, 0);

        [Fact]
        public async Task GetByIdAsync_IncluyeMascotaYDuenno()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync("Ana Mora");
            var mascota = await InsertarMascotaAsync(duenno.Id, "Luna");
            var cita = await InsertarCitaAsync(mascota.Id, FechaActual.AddDays(1));
            using var contexto = CrearContexto();

            // Act
            var resultado = await new CitaRepository(contexto).GetByIdAsync(cita.Id);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Luna", resultado.FkMascotaNavigation.Nombre);
            Assert.Equal("Ana Mora", resultado.FkMascotaNavigation.FkDuennoNavigation.Nombre);
        }

        // ---------- ExisteCitaAsync (regla: no duplicar citas) ----------

        [Fact]
        public async Task ExisteCitaAsync_MismaMascotaMismaFechaHora_RetornaTrue()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            var mascota = await InsertarMascotaAsync(duenno.Id);
            var fecha = FechaActual.AddDays(1);
            await InsertarCitaAsync(mascota.Id, fecha);
            using var contexto = CrearContexto();

            // Act
            var resultado = await new CitaRepository(contexto).ExisteCitaAsync(mascota.Id, fecha);

            // Assert
            Assert.True(resultado);
        }

        [Fact]
        public async Task ExisteCitaAsync_OtraHoraUOtraMascota_RetornaFalse()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            var luna = await InsertarMascotaAsync(duenno.Id, "Luna");
            var toby = await InsertarMascotaAsync(duenno.Id, "Toby");
            var fecha = FechaActual.AddDays(1);
            await InsertarCitaAsync(luna.Id, fecha);
            using var contexto = CrearContexto();
            var repositorio = new CitaRepository(contexto);

            // Act
            var otraHora = await repositorio.ExisteCitaAsync(luna.Id, fecha.AddMinutes(30));
            var otraMascota = await repositorio.ExisteCitaAsync(toby.Id, fecha);

            // Assert
            Assert.False(otraHora);
            Assert.False(otraMascota);
        }

        [Fact]
        public async Task ExisteCitaAsync_ExcluyendoLaMismaCita_RetornaFalse()
        {
            // Arrange: al editar una cita sin cambiarle la fecha no debe detectarse como duplicada
            var duenno = await InsertarDuennoAsync();
            var mascota = await InsertarMascotaAsync(duenno.Id);
            var fecha = FechaActual.AddDays(1);
            var cita = await InsertarCitaAsync(mascota.Id, fecha);
            using var contexto = CrearContexto();

            // Act
            var resultado = await new CitaRepository(contexto).ExisteCitaAsync(mascota.Id, fecha, cita.Id);

            // Assert
            Assert.False(resultado);
        }

        [Fact]
        public async Task CreateAsync_CitaDuplicada_LaBaseDeDatosLoImpide()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            var mascota = await InsertarMascotaAsync(duenno.Id);
            var fecha = FechaActual.AddDays(1);
            await InsertarCitaAsync(mascota.Id, fecha);

            // Act y Assert: el indice unico IX_Cita_FKMascota_FechaHora es el respaldo en BD
            await Assert.ThrowsAsync<DbUpdateException>(() => InsertarCitaAsync(mascota.Id, fecha, "Control"));
        }

        // ---------- ObtenerFuturasAsync ----------

        [Fact]
        public async Task ObtenerFuturasAsync_RetornaSoloFuturasOrdenadasPorFecha()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            var mascota = await InsertarMascotaAsync(duenno.Id);
            await InsertarCitaAsync(mascota.Id, FechaActual.AddDays(5), "Tercera");
            await InsertarCitaAsync(mascota.Id, FechaActual.AddDays(-2), "Pasada");
            await InsertarCitaAsync(mascota.Id, FechaActual.AddHours(1), "Primera");
            await InsertarCitaAsync(mascota.Id, FechaActual.AddDays(2), "Segunda");
            using var contexto = CrearContexto();

            // Act
            var resultado = await new CitaRepository(contexto).ObtenerFuturasAsync(FechaActual);

            // Assert
            Assert.Equal(["Primera", "Segunda", "Tercera"], resultado.Select(c => c.Motivo));
        }

        // ---------- ObtenerPorMascotaAsync (historial) ----------

        [Fact]
        public async Task ObtenerPorMascotaAsync_RetornaHistorialDeLaMascotaDelMasRecienteAlMasAntiguo()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            var luna = await InsertarMascotaAsync(duenno.Id, "Luna");
            var toby = await InsertarMascotaAsync(duenno.Id, "Toby");
            await InsertarCitaAsync(luna.Id, FechaActual.AddDays(-30), "Antigua");
            await InsertarCitaAsync(luna.Id, FechaActual.AddDays(3), "Proxima");
            await InsertarCitaAsync(toby.Id, FechaActual.AddDays(1), "De Toby");
            using var contexto = CrearContexto();

            // Act
            var resultado = await new CitaRepository(contexto).ObtenerPorMascotaAsync(luna.Id);

            // Assert
            Assert.Equal(["Proxima", "Antigua"], resultado.Select(c => c.Motivo));
        }

        [Fact]
        public async Task UpdateAsync_CambiaFechaYMotivo()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            var mascota = await InsertarMascotaAsync(duenno.Id);
            var cita = await InsertarCitaAsync(mascota.Id, FechaActual.AddDays(1));
            var nuevaFecha = FechaActual.AddDays(4);
            var cambios = new Cita { Id = cita.Id, FkMascota = mascota.Id, FechaHora = nuevaFecha, Motivo = "Control" };

            // Act
            bool resultado;
            using (var contexto = CrearContexto())
            {
                resultado = await new CitaRepository(contexto).UpdateAsync(cambios);
            }

            // Assert
            Assert.True(resultado);
            using var contextoVerificacion = CrearContexto();
            var actualizada = await new CitaRepository(contextoVerificacion).GetByIdAsync(cita.Id);
            Assert.Equal(nuevaFecha, actualizada!.FechaHora);
            Assert.Equal("Control", actualizada.Motivo);
        }
    }
}
