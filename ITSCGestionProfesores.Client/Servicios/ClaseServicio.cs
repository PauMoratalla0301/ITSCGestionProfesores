using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class ClaseServicio : IClaseServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/clase";

    public ClaseServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<ClaseDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<ClaseDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<ClaseDTO>> GetById(int id)
    {
        return await _httpServicio.Get<ClaseDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(ClaseDTO entidad)
    {
        var crearDTO = new CrearClaseDTO
        {
            Fecha = entidad.Fecha,
            HoraInicio = entidad.HoraInicio,
            HoraFin = entidad.HoraFin,
            Observaciones = entidad.Observaciones,
            Aula = entidad.Aula,
            AsignaturaId = entidad.AsignaturaId,
            ProfesorId = entidad.ProfesorId,
            Folio = entidad.Folio,
            NumeroClase = entidad.NumeroClase
        };

        var resultado = await _httpServicio.Post<CrearClaseDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, ClaseDTO entidad)
    {
        var actualizarDTO = new ActualizarClaseDTO
        {
            Id = id,
            Fecha = entidad.Fecha,
            HoraInicio = entidad.HoraInicio,
            HoraFin = entidad.HoraFin,
            Observaciones = entidad.Observaciones,
            Aula = entidad.Aula,
            AsignaturaId = entidad.AsignaturaId,
            ProfesorId = entidad.ProfesorId,
            Folio = entidad.Folio,
            NumeroClase = entidad.NumeroClase
        };

        var resultado = await _httpServicio.Put<ActualizarClaseDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<List<ClaseDTO>>> GetByAsignaturaId(int asignaturaId)
    {
        return await _httpServicio.Get<List<ClaseDTO>>($"{_urlBase}/GetByAsignatura/{asignaturaId}");
    }

    public async Task<HttpRespuesta<List<ClaseDTO>>> GetByProfesorId(int profesorId)
    {
        return await _httpServicio.Get<List<ClaseDTO>>($"{_urlBase}/GetByProfesor/{profesorId}");
    }

    public async Task<HttpRespuesta<List<ClaseDTO>>> GetByFecha(DateTime fecha)
    {
        return await _httpServicio.Get<List<ClaseDTO>>($"{_urlBase}/GetByFecha/{fecha:yyyy-MM-dd}");
    }

    public async Task<HttpRespuesta<ClaseDTO>> GetByFolio(int? folio)
    {
        return await _httpServicio.Get<ClaseDTO>($"{_urlBase}/GetByFolio/{folio}");
    }
}