using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Test.Dominio
{
    public class CitaTest
    {
        // Fecha fija para que las pruebas no dependan del reloj del sistema
        private static readonly DateTime FechaActual = new(2026, 12, 3, 10, 0, 0);

        [Fact]
        public void ValidarReglaNegocioFechaFutura_FechaPosterior_RetornaTrue()
        {
            // Arrange
            var cita = new Cita { FkMascota = 1, Motivo = "Vacuna", FechaHora = FechaActual.AddHours(1) };

            // Act
            var resultado = cita.ValidarReglaNegocioFechaFutura(FechaActual);

            // Assert
            Assert.True(resultado);
        }

        [Theory]
        [InlineData(0)]      // misma fecha y hora
        [InlineData(-1)]     // una hora antes
        [InlineData(-48)]    // dos dias antes
        public void ValidarReglaNegocioFechaFutura_FechaActualOPasada_RetornaFalse(int horas)
        {
            // Arrange
            var cita = new Cita { FkMascota = 1, Motivo = "Vacuna", FechaHora = FechaActual.AddHours(horas) };

            // Act
            var resultado = cita.ValidarReglaNegocioFechaFutura(FechaActual);

            // Assert
            Assert.False(resultado);
        }
    }
}
