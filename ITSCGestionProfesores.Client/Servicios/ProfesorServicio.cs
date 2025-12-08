using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class ProfesorServicio : IProfesorServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/profesor";

    public ProfesorServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<ProfesorDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<ProfesorDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<ProfesorDTO>> GetById(int id)
    {
        return await _httpServicio.Get<ProfesorDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(ProfesorDTO entidad)
    {
        var crearDTO = new CrearProfesorDTO
        {
            UsuarioId = entidad.UsuarioId,
            Especialidad = entidad.Especialidad,
            Legajo = entidad.Legajo,
            FechaIngreso = entidad.FechaIngreso,
            Telefono = entidad.Telefono,
            EmailInstitucional = entidad.EmailInstitucional
        };

        var resultado = await _httpServicio.Post<CrearProfesorDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, ProfesorDTO entidad)
    {
        var actualizarDTO = new ActualizarProfesorDTO
        {
            Id = id,
            Especialidad = entidad.Especialidad,
            Legajo = entidad.Legajo,
            FechaIngreso = entidad.FechaIngreso,
            Telefono = entidad.Telefono,
            EmailInstitucional = entidad.EmailInstitucional
        };

        var resultado = await _httpServicio.Put<ActualizarProfesorDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<ProfesorDTO>> GetByUsuarioId(int usuarioId)
    {
        return await _httpServicio.Get<ProfesorDTO>($"{_urlBase}/GetByUsuario/{usuarioId}");
    }

    public async Task<HttpRespuesta<ProfesorDTO>> GetByLegajo(string legajo)
    {
        return await _httpServicio.Get<ProfesorDTO>($"{_urlBase}/GetByLegajo/{legajo}");
    }

    public async Task<HttpRespuesta<List<ProfesorDTO>>> GetByEspecialidad(string especialidad)
    {
        return await _httpServicio.Get<List<ProfesorDTO>>($"{_urlBase}/GetByEspecialidad/{especialidad}");
    }

    public async Task<List<ProfesorDTO>> GetProfesores()
    {
        var respuesta = await GetAll();
        return respuesta.Exitoso && respuesta.Respuesta != null ? respuesta.Respuesta : new List<ProfesorDTO>();
    }

    public async Task<ProfesorDTO> GetProfesor(int id)
    {
        var respuesta = await GetById(id);
        return respuesta.Exitoso && respuesta.Respuesta != null ? respuesta.Respuesta : null;
    }
}
