using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class LibroTemaServicio : ILibroTemaServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/librotema";

    public LibroTemaServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<LibroTemaDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<LibroTemaDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<LibroTemaDTO>> GetById(int id)
    {
        return await _httpServicio.Get<LibroTemaDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(LibroTemaDTO entidad)
    {
        var crearDTO = new CrearLibroTemaDTO
        {
            TemasAbordados = entidad.TemasAbordados,
            ActividadesRealizadas = entidad.ActividadesRealizadas,
            MaterialUtilizado = entidad.MaterialUtilizado,
            TareaAsignada = entidad.TareaAsignada,
            ClaseId = entidad.ClaseId
        };

        var resultado = await _httpServicio.Post<CrearLibroTemaDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, LibroTemaDTO entidad)
    {
        var actualizarDTO = new ActualizarLibroTemaDTO
        {
            Id = id,
            TemasAbordados = entidad.TemasAbordados,
            ActividadesRealizadas = entidad.ActividadesRealizadas,
            MaterialUtilizado = entidad.MaterialUtilizado,
            TareaAsignada = entidad.TareaAsignada,
            ClaseId = entidad.ClaseId
        };

        var resultado = await _httpServicio.Put<ActualizarLibroTemaDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<LibroTemaDTO>> GetByClaseId(int claseId)
    {
        return await _httpServicio.Get<LibroTemaDTO>($"{_urlBase}/GetByClase/{claseId}");
    }

    public async Task<HttpRespuesta<List<LibroTemaDTO>>> GetByFechaRegistro(DateTime fecha)
    {
        return await _httpServicio.Get<List<LibroTemaDTO>>($"{_urlBase}/GetByFechaRegistro/{fecha:yyyy-MM-dd}");
    }
}