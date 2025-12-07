using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class EvaluacionFinalServicio : IEvaluacionFinalServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/evaluacionfinal";

    public EvaluacionFinalServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<EvaluacionFinalDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<EvaluacionFinalDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<EvaluacionFinalDTO>> GetById(int id)
    {
        return await _httpServicio.Get<EvaluacionFinalDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(EvaluacionFinalDTO entidad)
    {
        var crearDTO = new CrearEvaluacionFinalDTO
        {
            EvaluacionId = entidad.EvaluacionId,
            PresidenteMesa = entidad.PresidenteMesa,
            VocalMesa = entidad.VocalMesa,
            SecretarioMesa = entidad.SecretarioMesa,
            ObservacionesMesa = entidad.ObservacionesMesa,
            FechaActa = entidad.FechaActa,
            NumeroActa = entidad.NumeroActa
        };

        var resultado = await _httpServicio.Post<CrearEvaluacionFinalDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, EvaluacionFinalDTO entidad)
    {
        var actualizarDTO = new ActualizarEvaluacionFinalDTO
        {
            Id = id,
            EvaluacionId = entidad.EvaluacionId,
            PresidenteMesa = entidad.PresidenteMesa,
            VocalMesa = entidad.VocalMesa,
            SecretarioMesa = entidad.SecretarioMesa,
            ObservacionesMesa = entidad.ObservacionesMesa,
            FechaActa = entidad.FechaActa,
            NumeroActa = entidad.NumeroActa
        };

        var resultado = await _httpServicio.Put<ActualizarEvaluacionFinalDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<EvaluacionFinalDTO>> GetByEvaluacionId(int evaluacionId)
    {
        return await _httpServicio.Get<EvaluacionFinalDTO>($"{_urlBase}/GetByEvaluacion/{evaluacionId}");
    }

    public async Task<HttpRespuesta<List<EvaluacionFinalDTO>>> GetByPresidenteMesa(string presidente)
    {
        return await _httpServicio.Get<List<EvaluacionFinalDTO>>($"{_urlBase}/GetByPresidenteMesa/{presidente}");
    }

    public async Task<HttpRespuesta<List<EvaluacionFinalDTO>>> GetByNumeroActa(string numeroActa)
    {
        return await _httpServicio.Get<List<EvaluacionFinalDTO>>($"{_urlBase}/GetByNumeroActa/{numeroActa}");
    }
}