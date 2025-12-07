using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class TipoEvaluacionServicio : ITipoEvaluacionServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/tipoevaluacion";

    public TipoEvaluacionServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<TipoEvaluacionDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<TipoEvaluacionDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<TipoEvaluacionDTO>> GetById(int id)
    {
        return await _httpServicio.Get<TipoEvaluacionDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(TipoEvaluacionDTO entidad)
    {
        var crearDTO = new CrearTipoEvaluacionDTO
        {
            Nombre = entidad.Nombre,
            Descripcion = entidad.Descripcion,
            Peso = entidad.Peso
        };

        var resultado = await _httpServicio.Post<CrearTipoEvaluacionDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, TipoEvaluacionDTO entidad)
    {
        var actualizarDTO = new ActualizarTipoEvaluacionDTO
        {
            Id = id,
            Nombre = entidad.Nombre,
            Descripcion = entidad.Descripcion,
            Peso = entidad.Peso
        };

        var resultado = await _httpServicio.Put<ActualizarTipoEvaluacionDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<TipoEvaluacionDTO>> GetByNombre(string nombre)
    {
        return await _httpServicio.Get<TipoEvaluacionDTO>($"{_urlBase}/GetByNombre/{nombre}");
    }

    public async Task<HttpRespuesta<List<TipoEvaluacionDTO>>> GetByPeso(decimal peso)
    {
        return await _httpServicio.Get<List<TipoEvaluacionDTO>>($"{_urlBase}/GetByPeso/{peso}");
    }
}