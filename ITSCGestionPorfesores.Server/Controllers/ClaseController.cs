using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;


[ApiController]
[Route("api/[controller]")]
public class ClaseController : ControllerBase
{
    private readonly IClaseRepositorio _repositorio;
    private readonly IMapper _mapper;

    public ClaseController(IClaseRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<Clase>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Clase>> Get(int id)
    {
        Clase? clase = await _repositorio.SelectById(id);
        if (clase == null)
        {
            return NotFound();
        }
        return clase;
    }

    [HttpGet("GetByAsignatura/{asignaturaId:int}")]
    public async Task<ActionResult<List<Clase>>> GetByAsignatura(int asignaturaId)
    {
        return await _repositorio.SelectByAsignaturaId(asignaturaId);
    }

    [HttpGet("GetByProfesor/{profesorId:int}")]
    public async Task<ActionResult<List<Clase>>> GetByProfesor(int profesorId)
    {
        return await _repositorio.SelectByProfesorId(profesorId);
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearClaseDTO entidadDTO)
    {
        try
        {
            Clase entidad = _mapper.Map<Clase>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] Clase entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var clase = await _repositorio.SelectById(id);

        if (clase == null)
        {
            return NotFound("No existe la clase buscada.");
        }

        clase.Fecha = entidad.Fecha;
        clase.HoraInicio = entidad.HoraInicio;
        clase.HoraFin = entidad.HoraFin;
        clase.Observaciones = entidad.Observaciones;
        clase.Aula = entidad.Aula;
        clase.AsignaturaId = entidad.AsignaturaId;
        clase.ProfesorId = entidad.ProfesorId;
        clase.Folio = entidad.Folio;
        clase.NumeroClase = entidad.NumeroClase;
        clase.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, clase);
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
            return NotFound($"La clase {id} no existe.");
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