using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ITSCGestionProfesores.Client;
using ITSCGestionProfesores.Client.Servicios;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

builder.Services.AddScoped<IHttpServicio, HttpServicio>();


builder.Services.AddScoped<IProfesorServicio, ProfesorServicio>();
builder.Services.AddScoped<IAsignaturaServicio, AsignaturaServicio>();
builder.Services.AddScoped<IAlumnoServicio, AlumnoServicio>();
builder.Services.AddScoped<IClaseServicio, ClaseServicio>();
builder.Services.AddScoped<ILibroTemaServicio, LibroTemaServicio>();
builder.Services.AddScoped<IAsistenciaServicio, AsistenciaServicio>();
builder.Services.AddScoped<ITipoEvaluacionServicio, TipoEvaluacionServicio>();
builder.Services.AddScoped<IEvaluacionServicio, EvaluacionServicio>();
builder.Services.AddScoped<INotaServicio, NotaServicio>();
builder.Services.AddScoped<ISedeServicio, SedeServicio>();
builder.Services.AddScoped<IInscripcionServicio, InscripcionServicio>();
builder.Services.AddScoped<IEvaluacionFinalServicio, EvaluacionFinalServicio>();


await builder.Build().RunAsync();