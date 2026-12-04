namespace MascotasCostaRica.Application.Dtos;

// Patron Result: estandariza la respuesta de los servicios para que siempre devuelvan la misma estructura,
// no solo el dato, sino tambien si fue correcto, un mensaje y un codigo de estado.
// Las reglas de negocio no se manejan con excepciones sino con esta respuesta.
public class Respuesta<T>
{
    public bool EsCorrecto { get; set; }

    public string Mensaje { get; set; } = string.Empty;

    public int Codigo { get; set; }

    public T? Dato { get; set; }

    public Respuesta()
    {
        EsCorrecto = true;
        Mensaje = "Operación realizada correctamente.";
        Codigo = CodigosRespuesta.Correcto;
    }

    /// <summary>
    /// Marca la respuesta como fallida con el mensaje y codigo indicados.
    /// </summary>
    /// <param name="mensaje">Mensaje que se muestra al usuario.</param>
    /// <param name="codigo">Codigo de estado (ver <see cref="CodigosRespuesta"/>).</param>
    /// <returns>La misma respuesta, para poder retornarla directamente.</returns>
    public Respuesta<T> Error(string mensaje, int codigo)
    {
        EsCorrecto = false;
        Mensaje = mensaje;
        Codigo = codigo;
        return this;
    }
}

// Codigos de estado usados por los servicios (equivalentes a los codigos HTTP)
public static class CodigosRespuesta
{
    public const int Correcto = 200;
    public const int SolicitudInvalida = 400;
    public const int NoEncontrado = 404;
    public const int Conflicto = 409;
    public const int ErrorInterno = 500;
}
