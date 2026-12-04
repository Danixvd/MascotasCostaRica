using MascotasCostaRica.Web.ServiciosApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(opciones =>
{
    // Mensajes de model binding en español (por defecto vienen en ingles)
    var mensajes = opciones.ModelBindingMessageProvider;
    mensajes.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
    mensajes.SetValueMustNotBeNullAccessor(campo => $"El campo {campo} es obligatorio.");
    mensajes.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"El valor '{valor}' no es válido para {campo}.");
    mensajes.SetMissingBindRequiredValueAccessor(campo => $"El campo {campo} es obligatorio.");
    mensajes.SetValueIsInvalidAccessor(valor => $"El valor '{valor}' no es válido.");
    mensajes.SetNonPropertyValueMustBeANumberAccessor(() => "El valor debe ser un número.");
});

// Clientes de la API con IHttpClientFactory. La URL base y el tiempo de espera vienen de appsettings.json
// para no dejarlos quemados en el codigo. La app MVC no accede a la base de datos: todo pasa por la API.
var urlBaseApi = builder.Configuration["ApiMascotas:BaseUrl"]
    ?? throw new InvalidOperationException("Falta configurar ApiMascotas:BaseUrl en appsettings.json");
var tiempoEsperaApi = TimeSpan.FromSeconds(builder.Configuration.GetValue("ApiMascotas:Timeout", 30));

void ConfigurarClienteApi(HttpClient cliente)
{
    cliente.BaseAddress = new Uri(urlBaseApi);
    cliente.Timeout = tiempoEsperaApi;
}

builder.Services.AddHttpClient<IDuennoApi, DuennoApi>(ConfigurarClienteApi);
builder.Services.AddHttpClient<IMascotaApi, MascotaApi>(ConfigurarClienteApi);
builder.Services.AddHttpClient<ICitaApi, CitaApi>(ConfigurarClienteApi);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
