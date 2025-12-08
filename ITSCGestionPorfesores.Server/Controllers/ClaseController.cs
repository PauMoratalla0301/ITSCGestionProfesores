using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;


[ApiController]
[Route("api/Clases")]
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
    public async Task<ActionResult<List<ClaseDTO>>> Get()
    {
        try
        {
            // Obtener las entidades
            var clases = await _repositorio.Select();

            // Mapear a DTOs
            var clasesDTO = _mapper.Map<List<ClaseDTO>>(clases);

            return Ok(clasesDTO);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClaseDTO>> Get(int id)
    {
        try
        {
            Clase? clase = await _repositorio.SelectById(id);
            if (clase == null)
            {
                return NotFound($"Clase con ID {id} no encontrada");
            }

            var claseDTO = _mapper.Map<ClaseDTO>(clase);
            return Ok(claseDTO);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpGet("GetByAsignatura/{asignaturaId:int}")]
    public async Task<ActionResult<List<ClaseDTO>>> GetByAsignatura(int asignaturaId)
    {
        try
        {
            var clases = await _repositorio.SelectByAsignaturaId(asignaturaId);
            var clasesDTO = _mapper.Map<List<ClaseDTO>>(clases);
            return Ok(clasesDTO);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpGet("GetByProfesor/{profesorId:int}")]
    public async Task<ActionResult<List<ClaseDTO>>> GetByProfesor(int profesorId)
    {
        try
        {
            var clases = await _repositorio.SelectByProfesorId(profesorId);
            var clasesDTO = _mapper.Map<List<ClaseDTO>>(clases);
            return Ok(clasesDTO);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        try
        {
            var existe = await _repositorio.Existe(id);
            return Ok(existe);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearClaseDTO entidadDTO)
    {
        try
        {
            Clase entidad = _mapper.Map<Clase>(entidadDTO);
            var id = await _repositorio.Insert(entidad);
            return Ok(id);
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