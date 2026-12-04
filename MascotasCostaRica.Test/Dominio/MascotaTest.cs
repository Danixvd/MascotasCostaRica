using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Test.Dominio
{
    public class MascotaTest
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(15)]
        public void ValidarReglaNegocioEdad_EdadCeroOMayor_RetornaTrue(int edad)
        {
            // Arrange
            var mascota = new Mascota { Nombre = "Firulais", Especie = "Perro", Edad = edad };

            // Act
            var resultado = mascota.ValidarReglaNegocioEdad();

            // Assert
            Assert.True(resultado);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-10)]
        public void ValidarReglaNegocioEdad_EdadNegativa_RetornaFalse(int edad)
        {
            // Arrange
            var mascota = new Mascota { Nombre = "Firulais", Especie = "Perro", Edad = edad };

            // Act
            var resultado = mascota.ValidarReglaNegocioEdad();

            // Assert
            Assert.False(resultado);
        }
    }
}
