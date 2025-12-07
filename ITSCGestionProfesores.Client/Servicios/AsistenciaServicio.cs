using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class AsistenciaServicio : IAsistenciaServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/asistencia";

    public AsistenciaServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<AsistenciaDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<AsistenciaDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<AsistenciaDTO>> GetById(int id)
    {
        return await _httpServicio.Get<AsistenciaDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(AsistenciaDTO entidad)
    {
        var crearDTO = new CrearAsistenciaDTO
        {
            Fecha = entidad.Fecha,
            Estado = entidad.Estado,
            Observaciones = entidad.Observaciones,
            AlumnoId = entidad.AlumnoId,
            ClaseId = entidad.ClaseId
        };

        var resultado = await _httpServicio.Post<CrearAsistenciaDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, AsistenciaDTO entidad)
    {
        var actualizarDTO = new ActualizarAsistenciaDTO
        {
            Id = id,
            Fecha = entidad.Fecha,
            Estado = entidad.Estado,
            Observaciones = entidad.Observaciones,
            AlumnoId = entidad.AlumnoId,
            ClaseId = entidad.ClaseId
        };

        var resultado = await _httpServicio.Put<ActualizarAsistenciaDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<List<AsistenciaDTO>>> GetByAlumnoId(int alumnoId)
    {
        return await _httpServicio.Get<List<AsistenciaDTO>>($"{_urlBase}/GetByAlumno/{alumnoId}");
    }

    public async Task<HttpRespuesta<List<AsistenciaDTO>>> GetByClaseId(int claseId)
    {
        return await _httpServicio.Get<List<AsistenciaDTO>>($"{_urlBase}/GetByClase/{claseId}");
    }

    public async Task<HttpRespuesta<List<AsistenciaDTO>>> GetByEstado(string estado)
    {
        return await _httpServicio.Get<List<AsistenciaDTO>>($"{_urlBase}/GetByEstado/{estado}");
    }

    public async Task<HttpRespuesta<List<AsistenciaDTO>>> GetByAlumnoAndClase(int alumnoId, int claseId)
    {
        return await _httpServicio.Get<List<AsistenciaDTO>>($"{_urlBase}/GetByAlumnoAndClase/{alumnoId}/{claseId}");
    }
}