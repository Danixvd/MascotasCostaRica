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

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opciones =>
    {
        // Los errores de validacion de los DTOs ([Required], [Range]...) se devuelven con la misma estructura
        // Respuesta<T> que el resto de la API, en lugar del formato ProblemDetails por defecto
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            var mensajes = contexto.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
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
