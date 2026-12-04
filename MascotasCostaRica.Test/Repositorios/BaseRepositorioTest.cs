using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Data;
using MascotasCostaRica.Infrastructure.Repository;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Test.Repositorios
{
    // Base para las pruebas de integracion de los repositorios contra una base SQLite en memoria.
    // Cada prueba recibe una base nueva; la conexion se mantiene abierta porque al cerrarla SQLite borra la base en memoria
    public abstract class BaseRepositorioTest : IDisposable
    {
        private readonly SqliteConnection _conexion;
        private readonly DbContextOptions<ApplicationDbContext> _opciones;

        protected BaseRepositorioTest()
        {
            _conexion = new SqliteConnection("Data Source=:memory:");
            _conexion.Open();

            _opciones = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_conexion)
                .Options;

            using var contexto = CrearContexto();
            contexto.Database.EnsureCreated();
        }

        public void Dispose()
        {
            _conexion.Dispose();
            GC.SuppressFinalize(this);
        }

        // Se usa un contexto nuevo por operacion, igual que en la app (un contexto por peticion HTTP)
        protected ApplicationDbContext CrearContexto() => new(_opciones);

        protected async Task<Duenno> InsertarDuennoAsync(string nombre = "Juan Perez", string telefono = "88887777")
        {
            using var contexto = CrearContexto();
            var duenno = new Duenno { Nombre = nombre, Telefono = telefono };
            await new DuennoRepository(contexto).CreateAsync(duenno);
            return duenno;
        }

        protected async Task<Mascota> InsertarMascotaAsync(int duennoId, string nombre = "Firulais", int edad = 3)
        {
            using var contexto = CrearContexto();
            var mascota = new Mascota { Nombre = nombre, Especie = "Perro", Edad = edad, FkDuenno = duennoId };
            await new MascotaRepository(contexto).CreateAsync(mascota);
            return mascota;
        }

        protected async Task<Cita> InsertarCitaAsync(int mascotaId, DateTime fechaHora, string motivo = "Vacuna")
        {
            using var contexto = CrearContexto();
            var cita = new Cita { FkMascota = mascotaId, FechaHora = fechaHora, Motivo = motivo };
            await new CitaRepository(contexto).CreateAsync(cita);
            return cita;
        }
    }
}
