using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Test.Dominio
{
    public class DuennoTest
    {
        [Theory]
        [InlineData("88887777")]
        [InlineData("22223333")]
        public void ValidarReglaNegocioTelefono_OchoDigitos_RetornaTrue(string telefono)
        {
            // Arrange
            var duenno = new Duenno { Nombre = "Ana", Telefono = telefono };

            // Act
            var resultado = duenno.ValidarReglaNegocioTelefono();

            // Assert
            Assert.True(resultado);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("1234567")]      // 7 digitos
        [InlineData("123456789")]    // 9 digitos
        [InlineData("8888-7777")]    // con guion
        [InlineData("8888777a")]     // con letra
        [InlineData("８８８８７７７７")]     // digitos de ancho completo (\d de .NET los aceptaria)
        [InlineData("٨٨٨٨٧٧٧٧")]     // digitos arabigo-indicos
        public void ValidarReglaNegocioTelefono_FormatoInvalido_RetornaFalse(string telefono)
        {
            // Arrange
            var duenno = new Duenno { Nombre = "Ana", Telefono = telefono };

            // Act
            var resultado = duenno.ValidarReglaNegocioTelefono();

            // Assert
            Assert.False(resultado);
        }
    }
}
