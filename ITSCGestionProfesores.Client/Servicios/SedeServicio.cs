using ITSCGestionProfesores.Client.Servicios;
using ITSCGestionProfesores.Shared.DTO;
using System.Text.Json;

public class SedeServicio : ISedeServicio
{
    private readonly IHttpServicio _httpServicio;
    private readonly string _urlBase = "api/sede";

    public SedeServicio(IHttpServicio httpServicio)
    {
        _httpServicio = httpServicio;
    }

    public async Task<HttpRespuesta<List<SedeDTO>>> GetAll()
    {
        return await _httpServicio.Get<List<SedeDTO>>(_urlBase);
    }

    public async Task<HttpRespuesta<SedeDTO>> GetById(int id)
    {
        return await _httpServicio.Get<SedeDTO>($"{_urlBase}/{id}");
    }

    public async Task<HttpRespuesta<int>> Create(SedeDTO entidad)
    {
        var crearDTO = new CrearSedeDTO
        {
            Nombre = entidad.Nombre,
            Direccion = entidad.Direccion,
            Telefono = entidad.Telefono,
            Email = entidad.Email,
            Responsable = entidad.Responsable
        };

        var resultado = await _httpServicio.Post<CrearSedeDTO>(_urlBase, crearDTO);

        if (resultado.Exitoso && resultado.Respuesta is JsonElement jsonElement && jsonElement.TryGetInt32(out int idCreado))
        {
            return new HttpRespuesta<int>(idCreado, false, resultado.HttpResponseMessage);
        }

        return new HttpRespuesta<int>(0, true, resultado.HttpResponseMessage, resultado.ObtenerMensajeError());
    }

    public async Task<HttpRespuesta<bool>> Update(int id, SedeDTO entidad)
    {
        var actualizarDTO = new ActualizarSedeDTO
        {
            Id = id,
            Nombre = entidad.Nombre,
            Direccion = entidad.Direccion,
            Telefono = entidad.Telefono,
            Email = entidad.Email,
            Responsable = entidad.Responsable
        };

        var resultado = await _httpServicio.Put<ActualizarSedeDTO>($"{_urlBase}/{id}", actualizarDTO);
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

    public async Task<HttpRespuesta<SedeDTO>> GetByNombre(string nombre)
    {
        return await _httpServicio.Get<SedeDTO>($"{_urlBase}/GetByNombre/{nombre}");
    }

    public async Task<HttpRespuesta<List<SedeDTO>>> GetByResponsable(string responsable)
    {
        return await _httpServicio.Get<List<SedeDTO>>($"{_urlBase}/GetByResponsable/{responsable}");
    }
}