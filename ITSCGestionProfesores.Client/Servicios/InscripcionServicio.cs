using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class InscripcionServicio : IInscripcionServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/inscripcion";

    public InscripcionServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<InscripcionDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<InscripcionDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<InscripcionDTO>> GetById(int id)
    {
        return await _httpServicio.Get<InscripcionDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(InscripcionDTO entidad)
    {
        var crearDTO = new CrearInscripcionDTO
        {
            FechaInscripcion = entidad.FechaInscripcion,
            Estado = entidad.Estado,
            AlumnoId = entidad.AlumnoId,
            AsignaturaId = entidad.AsignaturaId
        };

        var resultado = await _httpServicio.Post<CrearInscripcionDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, InscripcionDTO entidad)
    {
        var actualizarDTO = new ActualizarInscripcionDTO
        {
            Id = id,
            FechaInscripcion = entidad.FechaInscripcion,
            Estado = entidad.Estado,
            AlumnoId = entidad.AlumnoId,
            AsignaturaId = entidad.AsignaturaId
        };

        var resultado = await _httpServicio.Put<ActualizarInscripcionDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<InscripcionDTO>> GetByAlumnoAndAsignatura(int alumnoId, int asignaturaId)
    {
        return await _httpServicio.Get<InscripcionDTO>($"{_urlBase}/GetByAlumnoAndAsignatura/{alumnoId}/{asignaturaId}");
    }

    public async Task<HttpRespuesta<List<InscripcionDTO>>> GetByAlumnoId(int alumnoId)
    {
        return await _httpServicio.Get<List<InscripcionDTO>>($"{_urlBase}/GetByAlumno/{alumnoId}");
    }

    public async Task<HttpRespuesta<List<InscripcionDTO>>> GetByAsignaturaId(int asignaturaId)
    {
        return await _httpServicio.Get<List<InscripcionDTO>>($"{_urlBase}/GetByAsignatura/{asignaturaId}");
    }

    public async Task<HttpRespuesta<List<InscripcionDTO>>> GetByEstado(string estado)
    {
        return await _httpServicio.Get<List<InscripcionDTO>>($"{_urlBase}/GetByEstado/{estado}");
    }
}