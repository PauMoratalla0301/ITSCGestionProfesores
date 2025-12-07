using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class InscripcionController : ControllerBase
{
    private readonly IInscripcionRepositorio _repositorio;
    private readonly IMapper _mapper;

    public InscripcionController(IInscripcionRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<Inscripcion>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Inscripcion>> Get(int id)
    {
        Inscripcion? inscripcion = await _repositorio.SelectById(id);
        if (inscripcion == null)
        {
            return NotFound();
        }
        return inscripcion;
    }

    [HttpGet("GetByAlumno/{alumnoId:int}")]
    public async Task<ActionResult<List<Inscripcion>>> GetByAlumno(int alumnoId)
    {
        return await _repositorio.SelectByAlumnoId(alumnoId);
    }

    [HttpGet("GetByAsignatura/{asignaturaId:int}")]
    public async Task<ActionResult<List<Inscripcion>>> GetByAsignatura(int asignaturaId)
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
    public async Task<ActionResult<int>> Post(CrearInscripcionDTO entidadDTO)
    {
        try
        {
            Inscripcion entidad = _mapper.Map<Inscripcion>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] Inscripcion entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var inscripcion = await _repositorio.SelectById(id);

        if (inscripcion == null)
        {
            return NotFound("No existe la inscripción buscada.");
        }

        inscripcion.FechaInscripcion = entidad.FechaInscripcion;
        inscripcion.Estado = entidad.Estado;
        inscripcion.AlumnoId = entidad.AlumnoId;
        inscripcion.AsignaturaId = entidad.AsignaturaId;
        inscripcion.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, inscripcion);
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
            return NotFound($"La inscripción {id} no existe.");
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