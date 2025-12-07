using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class AlumnoServicio : IAlumnoServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/alumno";

    public AlumnoServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<AlumnoDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<AlumnoDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<AlumnoDTO>> GetById(int id)
    {
        return await _httpServicio.Get<AlumnoDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(AlumnoDTO entidad)
    {
        var crearDTO = new CrearAlumnoDTO
        {
            UsuarioId = entidad.UsuarioId,
            Sexo = entidad.Sexo,
            FechaNacimiento = entidad.FechaNacimiento,
            Edad = entidad.Edad,
            CUIL = entidad.CUIL,
            Pais = entidad.Pais,
            Provincia = entidad.Provincia,
            Departamento = entidad.Departamento,
            TituloBase = entidad.TituloBase
        };

        var resultado = await _httpServicio.Post<CrearAlumnoDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, AlumnoDTO entidad)
    {
        var actualizarDTO = new ActualizarAlumnoDTO
        {
            Id = id,
            Sexo = entidad.Sexo,
            FechaNacimiento = entidad.FechaNacimiento,
            Edad = entidad.Edad,
            CUIL = entidad.CUIL,
            Pais = entidad.Pais,
            Provincia = entidad.Provincia,
            Departamento = entidad.Departamento,
            TituloBase = entidad.TituloBase
        };

        var resultado = await _httpServicio.Put<ActualizarAlumnoDTO>($"{_urlBase}/{id}", actualizarDTO);
        return new HttpRespuesta<bool>(resultado.Exitoso, resultado.Error, resultado.HttpResponseMessage);
    }

    public async Task<HttpRespuesta<bool>> Delete(int id)
    {
        var resultado = await _httpServicio.Delete($"{_urlBase}/{id}");
        return new HttpRespuesta<bool>(resultado.Exitoso, resultado.Error, resultado.HttpResponseMessage);
    }

    public async Task<HttpRespuesta<bool>> Existe(int id)
    {
        return await _httpServicio.Get<bool>($"{_urlBase}/existe/{id}");
    }

    public async Task<HttpRespuesta<AlumnoDTO>> GetByUsuarioId(int usuarioId)
    {
        return await _httpServicio.Get<AlumnoDTO>($"{_urlBase}/GetByUsuario/{usuarioId}");
    }

    public async Task<HttpRespuesta<AlumnoDTO>> GetByCUIL(string cuil)
    {
        return await _httpServicio.Get<AlumnoDTO>($"{_urlBase}/GetByCUIL/{cuil}");
    }

    public async Task<HttpRespuesta<List<AlumnoDTO>>> GetByProvincia(string provincia)
    {
        return await _httpServicio.Get<List<AlumnoDTO>>($"{_urlBase}/GetByProvincia/{provincia}");
    }

    public async Task<HttpRespuesta<List<AlumnoDTO>>> GetByPais(string pais)
    {
        return await _httpServicio.Get<List<AlumnoDTO>>($"{_urlBase}/GetByPais/{pais}");
    }
}