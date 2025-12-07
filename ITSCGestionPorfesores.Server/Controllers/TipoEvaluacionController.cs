using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TipoEvaluacionController : ControllerBase
{
    private readonly ITipoEvaluacionRepositorio _repositorio;
    private readonly IMapper _mapper;

    public TipoEvaluacionController(ITipoEvaluacionRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<TipoEvaluacion>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TipoEvaluacion>> Get(int id)
    {
        TipoEvaluacion? tipoEvaluacion = await _repositorio.SelectById(id);
        if (tipoEvaluacion == null)
        {
            return NotFound();
        }
        return tipoEvaluacion;
    }

    [HttpGet("GetByNombre/{nombre}")]
    public async Task<ActionResult<TipoEvaluacion>> GetByNombre(string nombre)
    {
        TipoEvaluacion? tipoEvaluacion = await _repositorio.SelectByNombre(nombre);
        if (tipoEvaluacion == null)
        {
            return NotFound();
        }
        return tipoEvaluacion;
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearTipoEvaluacionDTO entidadDTO)
    {
        try
        {
            TipoEvaluacion entidad = _mapper.Map<TipoEvaluacion>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] TipoEvaluacion entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var tipoEvaluacion = await _repositorio.SelectById(id);

        if (tipoEvaluacion == null)
        {
            return NotFound("No existe el tipo de evaluación buscado.");
        }

        tipoEvaluacion.Nombre = entidad.Nombre;
        tipoEvaluacion.Descripcion = entidad.Descripcion;
        tipoEvaluacion.Peso = entidad.Peso;
        tipoEvaluacion.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, tipoEvaluacion);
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
            return NotFound($"El tipo de evaluación {id} no existe.");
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