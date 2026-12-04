using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Test.Repositorios
{
    // Prueba el CRUD generico (Repository<T>) por medio de DuennoRepository y la consulta propia TieneMascotasAsync
    public class DuennoRepositoryTest : BaseRepositorioTest
    {
        // ---------- Create / GetById / GetAll ----------

        [Fact]
        public async Task CreateAsync_EntidadValida_GuardaYAsignaIdYFechaCreacion()
        {
            // Act
            var insertado = await InsertarDuennoAsync();

            // Assert
            Assert.True(insertado.Id > 0);
            using var contexto = CrearContexto();
            var guardado = await new DuennoRepository(contexto).GetByIdAsync(insertado.Id);
            Assert.NotNull(guardado);
            Assert.Equal("88887777", guardado.Telefono);
            Assert.NotEqual(default, guardado.FechaCreacion); // La llena el DEFAULT CURRENT_TIMESTAMP
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(999)]
        public async Task GetByIdAsync_IdInvalidoOInexistente_RetornaNull(int id)
        {
            // Arrange
            using var contexto = CrearContexto();

            // Act
            var resultado = await new DuennoRepository(contexto).GetByIdAsync(id);

            // Assert
            Assert.Null(resultado);
        }

        [Fact]
        public async Task GetAllAsync_VariosRegistros_RetornaTodosSinSeguimiento()
        {
            // Arrange
            await InsertarDuennoAsync("Juan");
            await InsertarDuennoAsync("Ana");
            using var contexto = CrearContexto();

            // Act
            var resultado = await new DuennoRepository(contexto).GetAllAsync();

            // Assert
            Assert.Equal(2, resultado.Count);
            Assert.Empty(contexto.ChangeTracker.Entries()); // Verifica el AsNoTracking de Consulta()
        }

        // ---------- Update ----------

        [Fact]
        public async Task UpdateAsync_Existe_ActualizaCamposYConservaFechaCreacion()
        {
            // Arrange
            var insertado = await InsertarDuennoAsync();
            DateTime fechaOriginal;
            using (var contextoLectura = CrearContexto())
            {
                fechaOriginal = (await new DuennoRepository(contextoLectura).GetByIdAsync(insertado.Id))!.FechaCreacion;
            }

            // Simula lo que llega desde el DTO: sin FechaCreacion
            var cambios = new Duenno { Id = insertado.Id, Nombre = "Pedro Rojas", Telefono = "22223333" };

            // Act
            bool resultado;
            using (var contexto = CrearContexto())
            {
                resultado = await new DuennoRepository(contexto).UpdateAsync(cambios);
            }

            // Assert
            Assert.True(resultado);
            using var contextoVerificacion = CrearContexto();
            var actualizado = await new DuennoRepository(contextoVerificacion).GetByIdAsync(insertado.Id);
            Assert.Equal("Pedro Rojas", actualizado!.Nombre);
            Assert.Equal("22223333", actualizado.Telefono);
            Assert.Equal(fechaOriginal, actualizado.FechaCreacion);
        }

        [Fact]
        public async Task UpdateAsync_NoExiste_RetornaFalse()
        {
            // Arrange
            using var contexto = CrearContexto();
            var cambios = new Duenno { Id = 999, Nombre = "Nadie", Telefono = "88887777" };

            // Act
            var resultado = await new DuennoRepository(contexto).UpdateAsync(cambios);

            // Assert
            Assert.False(resultado);
        }

        // ---------- Delete ----------

        [Fact]
        public async Task DeleteAsync_SinMascotas_EliminaElRegistro()
        {
            // Arrange
            var insertado = await InsertarDuennoAsync();

            // Act
            bool resultado;
            using (var contexto = CrearContexto())
            {
                resultado = await new DuennoRepository(contexto).DeleteAsync(insertado.Id);
            }

            // Assert
            Assert.True(resultado);
            using var contextoVerificacion = CrearContexto();
            Assert.Null(await new DuennoRepository(contextoVerificacion).GetByIdAsync(insertado.Id));
        }

        [Fact]
        public async Task DeleteAsync_NoExiste_RetornaFalse()
        {
            // Arrange
            using var contexto = CrearContexto();

            // Act
            var resultado = await new DuennoRepository(contexto).DeleteAsync(999);

            // Assert
            Assert.False(resultado);
        }

        [Fact]
        public async Task DeleteAsync_ConMascotas_LaBaseDeDatosLoImpide()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            await InsertarMascotaAsync(duenno.Id);
            using var contexto = CrearContexto();

            // Act y Assert: la FK con Restrict es el respaldo en BD de la regla de negocio
            await Assert.ThrowsAsync<DbUpdateException>(() => new DuennoRepository(contexto).DeleteAsync(duenno.Id));
        }

        // ---------- TieneMascotasAsync ----------

        [Fact]
        public async Task TieneMascotasAsync_ConMascotas_RetornaTrue()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            await InsertarMascotaAsync(duenno.Id);
            using var contexto = CrearContexto();

            // Act
            var resultado = await new DuennoRepository(contexto).TieneMascotasAsync(duenno.Id);

            // Assert
            Assert.True(resultado);
        }

        [Fact]
        public async Task TieneMascotasAsync_SinMascotas_RetornaFalse()
        {
            // Arrange
            var duenno = await InsertarDuennoAsync();
            using var contexto = CrearContexto();

            // Act
            var resultado = await new DuennoRepository(contexto).TieneMascotasAsync(duenno.Id);

            // Assert
            Assert.False(resultado);
        }
    }
}
