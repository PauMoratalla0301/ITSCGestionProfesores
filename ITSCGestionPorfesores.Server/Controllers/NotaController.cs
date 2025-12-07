using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class NotaController : ControllerBase
{
    private readonly INotaRepositorio _repositorio;
    private readonly IMapper _mapper;

    public NotaController(INotaRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<Nota>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Nota>> Get(int id)
    {
        Nota? nota = await _repositorio.SelectById(id);
        if (nota == null)
        {
            return NotFound();
        }
        return nota;
    }

    [HttpGet("GetByAlumno/{alumnoId:int}")]
    public async Task<ActionResult<List<Nota>>> GetByAlumno(int alumnoId)
    {
        return await _repositorio.SelectByAlumnoId(alumnoId);
    }

    [HttpGet("GetByEvaluacion/{evaluacionId:int}")]
    public async Task<ActionResult<List<Nota>>> GetByEvaluacion(int evaluacionId)
    {
        return await _repositorio.SelectByEvaluacionId(evaluacionId);
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearNotaDTO entidadDTO)
    {
        try
        {
            Nota entidad = _mapper.Map<Nota>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] Nota entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var nota = await _repositorio.SelectById(id);

        if (nota == null)
        {
            return NotFound("No existe la nota buscada.");
        }

        nota.Valor = entidad.Valor;
        nota.Observaciones = entidad.Observaciones;
        nota.AlumnoId = entidad.AlumnoId;
        nota.EvaluacionId = entidad.EvaluacionId;
        nota.EsTrabajoPractico = entidad.EsTrabajoPractico;
        nota.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, nota);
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
            return NotFound($"La nota {id} no existe.");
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