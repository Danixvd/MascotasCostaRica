using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Test.Repositorios
{
    public class MascotaRepositoryTest : BaseRepositorioTest
    {
        [Fact]
        public async Task GetAllAsync_IncluyeAlDuenno()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync("Ana Mora");
            await InsertarMascotaAsync(duenno.Id);
            using var contexto = CrearContexto();

            // Act
            var resultado = await new MascotaRepository(contexto).GetAllAsync();

            // Assert
            var mascota = Assert.Single(resultado);
            Assert.NotNull(mascota.FkDuennoNavigation);
            Assert.Equal("Ana Mora", mascota.FkDuennoNavigation.Nombre);
        }

        [Fact]
        public async Task ObtenerPorDuennoAsync_RetornaSoloLasDelDuennoOrdenadasPorNombre()
        {
            // Arrange
            var ana = await InsertarDuennoAsync("Ana");
            var luis = await InsertarDuennoAsync("Luis");
            await InsertarMascotaAsync(ana.Id, "Toby");
            await InsertarMascotaAsync(ana.Id, "Luna");
            await InsertarMascotaAsync(luis.Id, "Max");
            using var contexto = CrearContexto();

            // Act
            var resultado = await new MascotaRepository(contexto).ObtenerPorDuennoAsync(ana.Id);

            // Assert
            Assert.Equal(["Luna", "Toby"], resultado.Select(m => m.Nombre));
        }

        [Fact]
        public async Task ObtenerPorDuennoAsync_SinMascotas_RetornaListaVacia()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            using var contexto = CrearContexto();

            // Act
            var resultado = await new MascotaRepository(contexto).ObtenerPorDuennoAsync(duenno.Id);

            // Assert
            Assert.Empty(resultado);
        }

        [Fact]
        public async Task UpdateAsync_CambiaDatosYDuenno()
        {
            // Arrange
            var ana = await InsertarDuennoAsync("Ana");
            var luis = await InsertarDuennoAsync("Luis");
            var mascota = await InsertarMascotaAsync(ana.Id);
            var cambios = new Mascota { Id = mascota.Id, Nombre = "Michi", Especie = "Gato", Edad = 5, FkDuenno = luis.Id };

            // Act
            bool resultado;
            using (var contexto = CrearContexto())
            {
                resultado = await new MascotaRepository(contexto).UpdateAsync(cambios);
            }

            // Assert
            Assert.True(resultado);
            using var contextoVerificacion = CrearContexto();
            var actualizada = await new MascotaRepository(contextoVerificacion).GetByIdAsync(mascota.Id);
            Assert.Equal("Michi", actualizada!.Nombre);
            Assert.Equal("Gato", actualizada.Especie);
            Assert.Equal("Luis", actualizada.FkDuennoNavigation.Nombre);
        }

        [Fact]
        public async Task CreateAsync_EdadNegativa_LaBaseDeDatosLoImpide()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();

            // Act y Assert: el CHECK CK_Mascota_Edad es el respaldo en BD de la regla de negocio
            await Assert.ThrowsAsync<DbUpdateException>(() => InsertarMascotaAsync(duenno.Id, edad: -1));
        }

        [Fact]
        public async Task DeleteAsync_ConCitas_EliminaSusCitasEnCascada()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            var mascota = await InsertarMascotaAsync(duenno.Id);
            await InsertarCitaAsync(mascota.Id, new DateTime(2030, 1, 10, 9, 0, 0));
            await InsertarCitaAsync(mascota.Id, new DateTime(2030, 1, 11, 9, 0, 0));

            // Act
            bool resultado;
            using (var contexto = CrearContexto())
            {
                resultado = await new MascotaRepository(contexto).DeleteAsync(mascota.Id);
            }

            // Assert
            Assert.True(resultado);
            using var contextoVerificacion = CrearContexto();
            Assert.Empty(await new CitaRepository(contextoVerificacion).GetAllAsync());
        }
    }
}
