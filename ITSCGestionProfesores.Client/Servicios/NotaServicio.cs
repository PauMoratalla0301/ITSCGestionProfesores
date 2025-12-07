using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class NotaServicio : INotaServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/nota";

    public NotaServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<NotaDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<NotaDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<NotaDTO>> GetById(int id)
    {
        return await _httpServicio.Get<NotaDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(NotaDTO entidad)
    {
        var crearDTO = new CrearNotaDTO
        {
            Valor = entidad.Valor,
            Observaciones = entidad.Observaciones,
            AlumnoId = entidad.AlumnoId,
            EvaluacionId = entidad.EvaluacionId,
            EsTrabajoPractico = entidad.EsTrabajoPractico
        };

        var resultado = await _httpServicio.Post<CrearNotaDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, NotaDTO entidad)
    {
        var actualizarDTO = new ActualizarNotaDTO
        {
            Id = id,
            Valor = entidad.Valor,
            Observaciones = entidad.Observaciones,
            AlumnoId = entidad.AlumnoId,
            EvaluacionId = entidad.EvaluacionId,
            EsTrabajoPractico = entidad.EsTrabajoPractico
        };

        var resultado = await _httpServicio.Put<ActualizarNotaDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<List<NotaDTO>>> GetByAlumnoId(int alumnoId)
    {
        return await _httpServicio.Get<List<NotaDTO>>($"{_urlBase}/GetByAlumno/{alumnoId}");
    }

    public async Task<HttpRespuesta<List<NotaDTO>>> GetByEvaluacionId(int evaluacionId)
    {
        return await _httpServicio.Get<List<NotaDTO>>($"{_urlBase}/GetByEvaluacion/{evaluacionId}");
    }

    public async Task<HttpRespuesta<List<NotaDTO>>> GetByEsTrabajoPractico(bool esTrabajoPractico)
    {
        return await _httpServicio.Get<List<NotaDTO>>($"{_urlBase}/GetByEsTrabajoPractico/{esTrabajoPractico}");
    }

    public async Task<HttpRespuesta<List<NotaDTO>>> GetByAlumnoAndEvaluacion(int alumnoId, int evaluacionId)
    {
        return await _httpServicio.Get<List<NotaDTO>>($"{_urlBase}/GetByAlumnoAndEvaluacion/{alumnoId}/{evaluacionId}");
    }
}
