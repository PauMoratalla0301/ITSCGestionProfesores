using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class AsignaturaServicio : IAsignaturaServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/asignatura";

    public AsignaturaServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<AsignaturaDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<AsignaturaDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<AsignaturaDTO>> GetById(int id)
    {
        return await _httpServicio.Get<AsignaturaDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(AsignaturaDTO entidad)
    {
        var crearDTO = new CrearAsignaturaDTO
        {
            Nombre = entidad.Nombre,
            Codigo = entidad.Codigo,
            CargaHoraria = entidad.CargaHoraria,
            Descripcion = entidad.Descripcion,
            ProfesorId = entidad.ProfesorId
        };

        var resultado = await _httpServicio.Post<CrearAsignaturaDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, AsignaturaDTO entidad)
    {
        var actualizarDTO = new ActualizarAsignaturaDTO
        {
            Id = id,
            Nombre = entidad.Nombre,
            Codigo = entidad.Codigo,
            CargaHoraria = entidad.CargaHoraria,
            Descripcion = entidad.Descripcion,
            ProfesorId = entidad.ProfesorId
        };

        var resultado = await _httpServicio.Put<ActualizarAsignaturaDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<AsignaturaDTO>> GetByCodigo(string codigo)
    {
        return await _httpServicio.Get<AsignaturaDTO>($"{_urlBase}/GetByCodigo/{codigo}");
    }

    public async Task<HttpRespuesta<List<AsignaturaDTO>>> GetByProfesorId(int profesorId)
    {
        return await _httpServicio.Get<List<AsignaturaDTO>>($"{_urlBase}/GetByProfesor/{profesorId}");
    }

    public async Task<HttpRespuesta<List<AsignaturaDTO>>> GetByCargaHoraria(int cargaHoraria)
    {
        return await _httpServicio.Get<List<AsignaturaDTO>>($"{_urlBase}/GetByCargaHoraria/{cargaHoraria}");
    }
}
