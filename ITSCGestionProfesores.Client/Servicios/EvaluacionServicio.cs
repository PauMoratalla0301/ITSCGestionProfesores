using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class EvaluacionServicio : IEvaluacionServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/evaluacion";

    public EvaluacionServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<EvaluacionDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<EvaluacionDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<EvaluacionDTO>> GetById(int id)
    {
        return await _httpServicio.Get<EvaluacionDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(EvaluacionDTO entidad)
    {
        var crearDTO = new CrearEvaluacionDTO
        {
            Nombre = entidad.Nombre,
            Fecha = entidad.Fecha,
            Descripcion = entidad.Descripcion,
            TipoEvaluacionId = entidad.TipoEvaluacionId,
            AsignaturaId = entidad.AsignaturaId,
            Folio = entidad.Folio,
            SedeId = entidad.SedeId,
            HoraInicio = entidad.HoraInicio,
            HoraFin = entidad.HoraFin,
            Aula = entidad.Aula
        };

        var resultado = await _httpServicio.Post<CrearEvaluacionDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, EvaluacionDTO entidad)
    {
        var actualizarDTO = new ActualizarEvaluacionDTO
        {
            Id = id,
            Nombre = entidad.Nombre,
            Fecha = entidad.Fecha,
            Descripcion = entidad.Descripcion,
            TipoEvaluacionId = entidad.TipoEvaluacionId,
            AsignaturaId = entidad.AsignaturaId,
            Folio = entidad.Folio,
            SedeId = entidad.SedeId,
            HoraInicio = entidad.HoraInicio,
            HoraFin = entidad.HoraFin,
            Aula = entidad.Aula
        };

        var resultado = await _httpServicio.Put<ActualizarEvaluacionDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<EvaluacionDTO>> GetByFolio(string folio)
    {
        return await _httpServicio.Get<EvaluacionDTO>($"{_urlBase}/GetByFolio/{folio}");
    }

    public async Task<HttpRespuesta<List<EvaluacionDTO>>> GetByAsignaturaId(int asignaturaId)
    {
        return await _httpServicio.Get<List<EvaluacionDTO>>($"{_urlBase}/GetByAsignatura/{asignaturaId}");
    }

    public async Task<HttpRespuesta<List<EvaluacionDTO>>> GetByTipoEvaluacionId(int tipoEvaluacionId)
    {
        return await _httpServicio.Get<List<EvaluacionDTO>>($"{_urlBase}/GetByTipoEvaluacion/{tipoEvaluacionId}");
    }

    public async Task<HttpRespuesta<List<EvaluacionDTO>>> GetByFecha(DateTime fecha)
    {
        return await _httpServicio.Get<List<EvaluacionDTO>>($"{_urlBase}/GetByFecha/{fecha:yyyy-MM-dd}");
    }

    public async Task<HttpRespuesta<List<EvaluacionDTO>>> GetBySedeId(int? sedeId)
    {
        var url = sedeId.HasValue ?
            $"{_urlBase}/GetBySede/{sedeId.Value}" :
            $"{_urlBase}/GetBySede/null";
        return await _httpServicio.Get<List<EvaluacionDTO>>(url);
    }
}
