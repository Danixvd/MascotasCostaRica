# Mascotas Costa Rica

Sistema para la Clínica Veterinaria **Mascotas Costa Rica**: registro de dueños y mascotas, agenda de citas médicas e historial de cada mascota.

Caso práctico #2 · Programación Avanzada (SC-701) · Universidad Fidélitas

- **API REST** (ASP.NET Core) con todo el manejo de la información.
- **Aplicación MVC** para la parte visual, que consume la API.
- **SQL Server** + **Entity Framework Core**, patrón **Repository** e **inyección de dependencias** nativa de .NET.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server (la configuración usa la instancia local `.\SQLEXPRESS` con autenticación de Windows)
- Herramienta de Entity Framework: `dotnet tool install --global dotnet-ef`

## Cómo ejecutarlo

1. **Crear la base de datos** (aplica la migración `Inicial`):

   ```powershell
   dotnet ef database update -p MascotasCostaRica.Infrastructure -s MascotasCostaRica.API
   ```

   Si su SQL Server no es `.\SQLEXPRESS`, cambie `ConnectionStrings:DefaultConnection` en `MascotasCostaRica.API/appsettings.json`.

2. **Levantar la API** (primero):

   ```powershell
   dotnet run --project MascotasCostaRica.API --launch-profile http
   ```

   Documentación interactiva (Scalar): http://localhost:5135/scalar

3. **Levantar la aplicación MVC** (en otra terminal):

   ```powershell
   dotnet run --project MascotasCostaRica.Web --launch-profile http
   ```

   Abrir http://localhost:5089

**En Visual Studio:** el archivo `MascotasCostaRica.slnLaunch` trae el perfil **"API + Web"** que arranca ambos proyectos a la vez (selecciónelo en la lista de perfiles de inicio). Si no aparece, use *clic derecho en la solución → Configurar proyectos de inicio → Varios proyectos de inicio* y marque `MascotasCostaRica.API` y `MascotasCostaRica.Web`.

4. **Pruebas automatizadas:**

   ```powershell
   dotnet test
   ```

El archivo `MascotasCostaRica.API/MascotasCostaRica.API.http` tiene ejemplos de todas las peticiones, incluidos los casos que rompen las reglas de negocio.

## Arquitectura

```
MascotasCostaRica.Web (MVC) ──HTTP──► MascotasCostaRica.API ──► Application ──► Infrastructure ──► SQL Server
                                                                    │                 │
                                                                    └──── Domain ◄────┘
```

| Proyecto | Responsabilidad |
|---|---|
| `MascotasCostaRica.Domain` | Entidades (`Duenno`, `Mascota`, `Cita`) y sus reglas de negocio. |
| `MascotasCostaRica.Infrastructure` | `ApplicationDbContext`, migraciones y repositorios (`IRepository<T>` genérico + repositorios específicos). |
| `MascotasCostaRica.Application` | DTOs con validaciones, `Respuesta<T>` (patrón Result), AutoMapper y servicios con la lógica de negocio. |
| `MascotasCostaRica.API` | Controladores REST, middleware global de excepciones y documentación con Scalar. |
| `MascotasCostaRica.Web` | Vistas MVC (DataTables, modales, SweetAlert) y clientes HTTP de la API. No accede a la base de datos. |
| `MascotasCostaRica.Test` | Pruebas unitarias (xUnit + Moq) y de integración de repositorios (SQLite en memoria). |

Todas las respuestas de la API tienen la misma forma:

```json
{ "esCorrecto": true, "mensaje": "Cita agendada correctamente.", "codigo": 200, "dato": { } }
```

Las reglas de negocio que no se cumplen se devuelven como `esCorrecto: false` con su código (400, 404 o 409); no se manejan con excepciones. Los errores de formato (JSON mal formado, tipos incorrectos, rutas inexistentes) también responden con esta estructura y mensajes en español.

## Endpoints de la API

| Recurso | Endpoints |
|---|---|
| Dueños | `GET /api/Duennos` · `GET /api/Duennos/{id}` · `GET /api/Duennos/{id}/Mascotas` · `POST` · `PUT /{id}` · `DELETE /{id}` |
| Mascotas | `GET /api/Mascotas` · `GET /api/Mascotas/{id}` · `GET /api/Mascotas/{id}/Citas` (historial) · `POST` · `PUT /{id}` · `DELETE /{id}` |
| Citas | `GET /api/Citas` · `GET /api/Citas/Futuras` · `GET /api/Citas/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` |

## Requisitos del caso y dónde se cumplen

| Requisito | Implementación |
|---|---|
| Registrar, listar, editar dueños (nombre y teléfono) | `DuennoServicio`, `DuennosController`, pantalla **Dueños** |
| Eliminar dueño solo si no tiene mascotas | `DuennoServicio.EliminarDuennoAsync` (409) + FK `Restrict` en BD |
| Teléfono con formato válido (8 dígitos) | `Duenno.ValidarReglaNegocioTelefono()` + `[RegularExpression]` en `DuennoDto` |
| Registrar mascotas (nombre, especie, edad) asociadas a un dueño | `MascotaServicio` valida que el dueño exista |
| Ver mascotas por dueño | `GET /api/Duennos/{id}/Mascotas`, filtro en pantalla **Mascotas** |
| Editar / eliminar mascotas | `MascotaServicio`; al eliminar se borra su historial (Cascade) |
| Edad >= 0 (y como máximo 150 años) | `Mascota.ValidarReglaNegocioEdad()` + `[Range]` en DTO + `CHECK` en BD |
| Agendar citas (mascota, fecha, motivo) | `CitaServicio.CrearCitaAsync` (además exige fecha futura) |
| Citas futuras ordenadas por fecha | `GET /api/Citas/Futuras`, pestaña **Próximas citas** |
| Historial de citas por mascota | `GET /api/Mascotas/{id}/Citas`, pestaña **Historial por mascota** |
| Sin dos citas de la misma mascota a la misma fecha y hora | `CitaServicio` (409) + índice único `(FKMascota, FechaHora)` en BD |
| No repetir IDs | Llaves primarias `IDENTITY` generadas por SQL Server (al crear se ignora cualquier `id` enviado) |
| SQL Server + EF Core, Repository, inyección de dependencias | `ApplicationDbContext`, `Repository<T>`, registros en `Program.cs` |

## Pruebas

- **Dominio:** reglas de teléfono, edad y fecha futura.
- **Repositorios:** CRUD, consultas propias, cascada, y que la BD rechace duplicados, edades negativas y eliminar dueños con mascotas.
- **Servicios:** cada regla de negocio con repositorios simulados (Moq) y un reloj simulado (`IReloj`).
- **DTOs:** validaciones de los DataAnnotations (teléfono, edad y fecha obligatorias).
- **Mapeo:** configuración de AutoMapper válida.
