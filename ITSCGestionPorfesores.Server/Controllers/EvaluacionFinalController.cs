using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EvaluacionFinalController : ControllerBase
{
    private readonly IEvaluacionFinalRepositorio _repositorio;
    private readonly IMapper _mapper;

    public EvaluacionFinalController(IEvaluacionFinalRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<EvaluacionFinal>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EvaluacionFinal>> Get(int id)
    {
        EvaluacionFinal? evaluacionFinal = await _repositorio.SelectById(id);
        if (evaluacionFinal == null)
        {
            return NotFound();
        }
        return evaluacionFinal;
    }

    [HttpGet("GetByEvaluacion/{evaluacionId:int}")]
    public async Task<ActionResult<EvaluacionFinal>> GetByEvaluacion(int evaluacionId)
    {
        EvaluacionFinal? evaluacionFinal = await _repositorio.SelectByEvaluacionId(evaluacionId);
        if (evaluacionFinal == null)
        {
            return NotFound();
        }
        return evaluacionFinal;
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearEvaluacionFinalDTO entidadDTO)
    {
        try
        {
            EvaluacionFinal entidad = _mapper.Map<EvaluacionFinal>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] EvaluacionFinal entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var evaluacionFinal = await _repositorio.SelectById(id);

        if (evaluacionFinal == null)
        {
            return NotFound("No existe la evaluación final buscada.");
        }

        evaluacionFinal.EvaluacionId = entidad.EvaluacionId;
        evaluacionFinal.PresidenteMesa = entidad.PresidenteMesa;
        evaluacionFinal.VocalMesa = entidad.VocalMesa;
        evaluacionFinal.SecretarioMesa = entidad.SecretarioMesa;
        evaluacionFinal.ObservacionesMesa = entidad.ObservacionesMesa;
        evaluacionFinal.FechaActa = entidad.FechaActa;
        evaluacionFinal.NumeroActa = entidad.NumeroActa;
        evaluacionFinal.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, evaluacionFinal);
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
            return NotFound($"La evaluación final {id} no existe.");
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