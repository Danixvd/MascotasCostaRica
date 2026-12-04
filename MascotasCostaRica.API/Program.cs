using MascotasCostaRica.Application.Mapping;
using MascotasCostaRica.Application.Services;
using MascotasCostaRica.Infrastructure.Data;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
