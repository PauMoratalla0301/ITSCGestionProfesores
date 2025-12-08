using ITSCGestionProfesores.Client;
using ITSCGestionProfesores.Client.Services;
using ITSCGestionProfesores.Client.Servicios;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Obtener la URL base del API
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configurar HttpClient base
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// Registrar servicios
builder.Services.AddScoped<IAlumnoService, AlumnoService>();
builder.Services.AddScoped<INotaService, NotaService>();
builder.Services.AddScoped<IAsistenciaService, AsistenciaService>();
builder.Services.AddScoped<IAsignaturaService, AsignaturaService>();
builder.Services.AddScoped<IEvaluacionService, EvaluacionService>();
builder.Services.AddScoped<IClaseService, ClaseService>();
builder.Services.AddScoped<IInscripcionServicio, InscripcionServicio>();
//builder.Services.AddScoped<DialogServicie>(); // Si usas diálogos

await builder.Build().RunAsync();