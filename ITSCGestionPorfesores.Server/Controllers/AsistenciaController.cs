using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AsistenciaController : ControllerBase
{
    private readonly IAsistenciaRepositorio _repositorio;
    private readonly IMapper _mapper;

    public AsistenciaController(IAsistenciaRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<Asistencia>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Asistencia>> Get(int id)
    {
        Asistencia? asistencia = await _repositorio.SelectById(id);
        if (asistencia == null)
        {
            return NotFound();
        }
        return asistencia;
    }

    [HttpGet("GetByAlumno/{alumnoId:int}")]
    public async Task<ActionResult<List<Asistencia>>> GetByAlumno(int alumnoId)
    {
        return await _repositorio.SelectByAlumnoId(alumnoId);
    }

    [HttpGet("GetByClase/{claseId:int}")]
    public async Task<ActionResult<List<Asistencia>>> GetByClase(int claseId)
    {
        return await _repositorio.SelectByClaseId(claseId);
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearAsistenciaDTO entidadDTO)
    {
        try
        {
            Asistencia entidad = _mapper.Map<Asistencia>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] Asistencia entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var asistencia = await _repositorio.SelectById(id);

        if (asistencia == null)
        {
            return NotFound("No existe la asistencia buscada.");
        }

        asistencia.Fecha = entidad.Fecha;
        asistencia.Estado = entidad.Estado;
        asistencia.Observaciones = entidad.Observaciones;
        asistencia.AlumnoId = entidad.AlumnoId;
        asistencia.ClaseId = entidad.ClaseId;
        asistencia.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, asistencia);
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
            return NotFound($"La asistencia {id} no existe.");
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