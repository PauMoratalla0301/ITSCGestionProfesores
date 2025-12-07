using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SedeController : ControllerBase
{
    private readonly ISedeRepositorio _repositorio;
    private readonly IMapper _mapper;

    public SedeController(ISedeRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<Sede>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Sede>> Get(int id)
    {
        Sede? sede = await _repositorio.SelectById(id);
        if (sede == null)
        {
            return NotFound();
        }
        return sede;
    }

    [HttpGet("GetByNombre/{nombre}")]
    public async Task<ActionResult<Sede>> GetByNombre(string nombre)
    {
        Sede? sede = await _repositorio.SelectByNombre(nombre);
        if (sede == null)
        {
            return NotFound();
        }
        return sede;
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearSedeDTO entidadDTO)
    {
        try
        {
            Sede entidad = _mapper.Map<Sede>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] Sede entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var sede = await _repositorio.SelectById(id);

        if (sede == null)
        {
            return NotFound("No existe la sede buscada.");
        }

        sede.Nombre = entidad.Nombre;
        sede.Direccion = entidad.Direccion;
        sede.Telefono = entidad.Telefono;
        sede.Email = entidad.Email;
        sede.Responsable = entidad.Responsable;
        sede.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, sede);
            return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existe = await _repositorio.Existe(id);
        if (!existe)
        {
            return NotFound($"La sede {id} no existe.");
        }
        if (await _repositorio.Delete(id))
        {
            return Ok();
        }
        else
        {
            return BadRequest();
        }
    }
}