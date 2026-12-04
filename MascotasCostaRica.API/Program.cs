using MascotasCostaRica.API.Middleware;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Mapping;
using MascotasCostaRica.Application.Services;
using MascotasCostaRica.Infrastructure.Data;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(opciones =>
    {
        // El parametro del body (ej. DuennoDto duenno) no genera el mensaje en ingles "The duenno field is required."
        opciones.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

        // Mensajes de model binding en español (por defecto vienen en ingles)
        var mensajes = opciones.ModelBindingMessageProvider;
        mensajes.SetMissingRequestBodyRequiredValueAccessor(() => "Debe enviar los datos en el cuerpo de la solicitud.");
        mensajes.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
        mensajes.SetValueMustNotBeNullAccessor(campo => $"El campo {campo} es obligatorio.");
        mensajes.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"El valor '{valor}' no es válido para {campo}.");
        mensajes.SetMissingBindRequiredValueAccessor(campo => $"El campo {campo} es obligatorio.");
        mensajes.SetValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
        mensajes.SetNonPropertyValueMustBeANumberAccessor(() => "El valor debe ser un número.");
    })
    .ConfigureApiBehaviorOptions(opciones =>
    {
        // Sin ProblemDetails para 404/405/415: esos codigos los responde UseStatusCodePages con Respuesta<T>
        opciones.SuppressMapClientErrors = true;

        // Los errores de validacion de los DTOs ([Required], [Range]...) se devuelven con la misma estructura
        // Respuesta<T> que el resto de la API, en lugar del formato ProblemDetails por defecto
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            var mensajes = contexto.ModelState
                .SelectMany(campo => campo.Value!.Errors.Select(error => MensajeValidacion(campo.Key, error)))
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Distinct();

            var mensaje = string.Join(" ", mensajes);
            var respuesta = new Respuesta<object>().Error(
                string.IsNullOrWhiteSpace(mensaje) ? "Los datos enviados no son válidos." : mensaje,
                CodigosRespuesta.SolicitudInvalida);

            return new BadRequestObjectResult(respuesta);
        };
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios (Scoped: una instancia por peticion HTTP, igual que el DbContext)
builder.Services.AddScoped<IDuennoRepository, DuennoRepository>();
builder.Services.AddScoped<IMascotaRepository, MascotaRepository>();
builder.Services.AddScoped<ICitaRepository, CitaRepository>();

// Servicios de la capa de aplicacion
builder.Services.AddScoped<IDuennoServicio, DuennoServicio>();
builder.Services.AddScoped<IMascotaServicio, MascotaServicio>();
builder.Services.AddScoped<ICitaServicio, CitaServicio>();
builder.Services.AddSingleton<IReloj, RelojSistema>(); // Singleton: no tiene estado, una sola instancia para toda la app

// AutoMapper con el perfil MapeoClases
builder.Services.AddAutoMapper(cfg => { }, typeof(MapeoClases));

var app = builder.Build();

// Primer middleware del pipeline para que capture los errores de todo lo que sigue
app.UseMiddleware<MiddlewareGlobalExceptionHandler>();

// Las respuestas de error sin cuerpo (ruta inexistente, metodo no permitido, body que no es JSON)
// tambien se devuelven como Respuesta<T> en español
app.UseStatusCodePages(async contexto =>
{
    var codigo = contexto.HttpContext.Response.StatusCode;
    var mensaje = codigo switch
    {
        StatusCodes.Status404NotFound => "El recurso solicitado no existe.",
        StatusCodes.Status405MethodNotAllowed => "El método HTTP no está permitido para este recurso.",
        StatusCodes.Status415UnsupportedMediaType => "Los datos deben enviarse en formato JSON (Content-Type: application/json).",
        _ => "No se pudo procesar la solicitud."
    };

    await contexto.HttpContext.Response.WriteAsJsonAsync(new Respuesta<object>().Error(mensaje, codigo));
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(opciones => opciones.WithTitle("API Mascotas Costa Rica")); // Documentacion en /scalar
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Traduce un error de validacion a un mensaje en español. Los errores de JSON mal formado o con tipos
// incorrectos llegan con la llave "$" o "$.campo" y un mensaje tecnico en ingles de System.Text.Json
static string MensajeValidacion(string llave, Microsoft.AspNetCore.Mvc.ModelBinding.ModelError error)
{
    if (!llave.StartsWith('$') && error.Exception is null)
    {
        return error.ErrorMessage;
    }

    var campo = llave.TrimStart('$', '.');
    return string.IsNullOrEmpty(campo)
        ? "El JSON enviado no tiene un formato válido."
        : $"El valor del campo '{campo}' no tiene un formato válido.";
}
