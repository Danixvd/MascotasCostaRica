using System.ComponentModel.DataAnnotations;
using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Test.Dtos
{
    // Prueba las DataAnnotations de los DTOs, que son las que la API usa para responder 400 antes de llegar al servicio
    public class ValidacionDtosTest
    {
        private static List<string> Validar(object dto)
        {
            var resultados = new List<ValidationResult>();
            Validator.TryValidateObject(dto, new ValidationContext(dto), resultados, validateAllProperties: true);
            return resultados.Select(r => r.ErrorMessage!).ToList();
        }

        private static MascotaDto MascotaValida() => new() { Nombre = "Luna", Especie = "Gato", Edad = 3, FkDuenno = 1 };

        private static CitaDto CitaValida() => new() { FkMascota = 1, FechaHora = new DateTime(2030, 1, 1, 9, 0, 0), Motivo = "Vacuna" };

        [Theory]
        [InlineData("88887777", true)]
        [InlineData("８８８８７７７７", false)] // digitos de ancho completo
        [InlineData("8888 7777", false)]
        public void DuennoDto_ValidaElFormatoDelTelefono(string telefono, bool esValido)
        {
            // Act
            var errores = Validar(new DuennoDto { Nombre = "Ana", Telefono = telefono });

            // Assert
            Assert.Equal(esValido, errores.Count == 0);
        }

        [Fact]
        public void MascotaDto_SinEdad_RetornaEdadObligatoria()
        {
            // Arrange: si la edad no viene en el JSON queda en null (antes quedaba en 0 y se guardaba sin avisar)
            var mascota = MascotaValida();
            mascota.Edad = null;

            // Act
            var errores = Validar(mascota);

            // Assert
            Assert.Equal(["La edad es obligatoria."], errores);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(151)]
        public void MascotaDto_EdadFueraDelRango_RetornaError(int edad)
        {
            // Arrange
            var mascota = MascotaValida();
            mascota.Edad = edad;

            // Act
            var errores = Validar(mascota);

            // Assert
            Assert.Equal(["La edad debe estar entre 0 y 150 años."], errores);
        }

        [Fact]
        public void CitaDto_SinFecha_RetornaFechaObligatoria()
        {
            // Arrange
            var cita = CitaValida();
            cita.FechaHora = null;

            // Act
            var errores = Validar(cita);

            // Assert
            Assert.Equal(["La fecha y hora son obligatorias."], errores);
        }

        [Fact]
        public void DtosValidos_NoTienenErrores()
        {
            Assert.Empty(Validar(MascotaValida()));
            Assert.Empty(Validar(CitaValida()));
        }
    }
}
