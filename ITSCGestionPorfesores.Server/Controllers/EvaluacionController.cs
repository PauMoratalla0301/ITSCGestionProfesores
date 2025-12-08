using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/Evaluaciones")]
public class EvaluacionController : ControllerBase
{
    private readonly IEvaluacionRepositorio _repositorio;
    private readonly IMapper _mapper;

    public EvaluacionController(IEvaluacionRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<Evaluacion>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Evaluacion>> Get(int id)
    {
        Evaluacion? evaluacion = await _repositorio.SelectById(id);
        if (evaluacion == null)
        {
            return NotFound();
        }
        return evaluacion;
    }

    [HttpGet("GetByFolio/{folio}")]
    public async Task<ActionResult<Evaluacion>> GetByFolio(string folio)
    {
        Evaluacion? evaluacion = await _repositorio.SelectByFolio(folio);
        if (evaluacion == null)
        {
            return NotFound();
        }
        return evaluacion;
    }

    [HttpGet("GetByAsignatura/{asignaturaId:int}")]
    public async Task<ActionResult<List<Evaluacion>>> GetByAsignatura(int asignaturaId)
    {
        return await _repositorio.SelectByAsignaturaId(asignaturaId);
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearEvaluacionDTO entidadDTO)
    {
        try
        {
            Evaluacion entidad = _mapper.Map<Evaluacion>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] Evaluacion entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var evaluacion = await _repositorio.SelectById(id);

        if (evaluacion == null)
        {
            return NotFound("No existe la evaluación buscada.");
        }

        evaluacion.Nombre = entidad.Nombre;
        evaluacion.Fecha = entidad.Fecha;
        evaluacion.Descripcion = entidad.Descripcion;
        evaluacion.TipoEvaluacionId = entidad.TipoEvaluacionId;
        evaluacion.AsignaturaId = entidad.AsignaturaId;
        evaluacion.Folio = entidad.Folio;
        evaluacion.SedeId = entidad.SedeId;
        evaluacion.HoraInicio = entidad.HoraInicio;
        evaluacion.HoraFin = entidad.HoraFin;
        evaluacion.Aula = entidad.Aula;
        evaluacion.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, evaluacion);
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
            return NotFound($"La evaluación {id} no existe.");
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