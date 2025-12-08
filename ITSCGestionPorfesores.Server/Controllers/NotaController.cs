using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared;

[ApiController]
[Route("api/[controller]")]
public class AsignaturaController : ControllerBase
{
    private readonly IAsignaturaRepositorio _repositorio;
    private readonly IMapper _mapper;
    private readonly ILogger<AsignaturaController> _logger;

    public AsignaturaController(IAsignaturaRepositorio repositorio,
                               IMapper mapper,
                               ILogger<AsignaturaController> logger)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _logger = logger;
    }

    // GET: api/asignatura
    [HttpGet]
    public async Task<ActionResult<ResponseDTO<List<AsignaturaDTO>>>> Get()
    {
        try
        {
            var asignaturas = await _repositorio.Select();
            var asignaturasDTO = _mapper.Map<List<AsignaturaDTO>>(asignaturas);

            return Ok(new ResponseDTO<List<AsignaturaDTO>>
            {
                Success = true,
                Data = asignaturasDTO,
                Message = "Asignaturas obtenidas correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener asignaturas");
            return StatusCode(500, new ResponseDTO<List<AsignaturaDTO>>
            {
                Success = false,
                Message = "Error interno del servidor"
            });
        }
    }

    // GET: api/asignatura/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResponseDTO<AsignaturaDTO>>> Get(int id)
    {
        try
        {
            var asignatura = await _repositorio.SelectById(id);
            if (asignatura == null)
            {
                return NotFound(new ResponseDTO<AsignaturaDTO>
                {
                    Success = false,
                    Message = $"Asignatura con ID {id} no encontrada"
                });
            }

            var asignaturaDTO = _mapper.Map<AsignaturaDTO>(asignatura);

            return Ok(new ResponseDTO<AsignaturaDTO>
            {
                Success = true,
                Data = asignaturaDTO,
                Message = "Asignatura obtenida correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener asignatura");
            return StatusCode(500, new ResponseDTO<AsignaturaDTO>
            {
                Success = false,
                Message = "Error interno del servidor"
            });
        }
    }

    // GET: api/asignatura/profesor/5
    [HttpGet("profesor/{profesorId:int}")]
    public async Task<ActionResult<ResponseDTO<List<AsignaturaDTO>>>> GetByProfesor(int profesorId)
    {
        try
        {
            // Asumiendo que tu repositorio tiene este método
            var asignaturas = await _repositorio.SelectByProfesorId(profesorId);
            var asignaturasDTO = _mapper.Map<List<AsignaturaDTO>>(asignaturas);

            return Ok(new ResponseDTO<List<AsignaturaDTO>>
            {
                Success = true,
                Data = asignaturasDTO,
                Message = "Asignaturas obtenidas correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener asignaturas por profesor");
            return StatusCode(500, new ResponseDTO<List<AsignaturaDTO>>
            {
                Success = false,
                Message = "Error interno del servidor"
            });
        }
    }
}