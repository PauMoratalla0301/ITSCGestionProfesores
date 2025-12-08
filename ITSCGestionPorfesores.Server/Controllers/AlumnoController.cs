using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/Alumnos")]
public class AlumnoController : ControllerBase
{
    private readonly IAlumnoRepositorio _repositorio;
    private readonly IMapper _mapper;
    private readonly ILogger<AlumnoController> _logger;

    public AlumnoController(IAlumnoRepositorio repositorio, IMapper mapper, ILogger<AlumnoController> logger)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _logger = logger;
    }

    // GET: api/alumno
    [HttpGet]
    public async Task<ActionResult<ResponseDTO<List<AlumnoDTO>>>> Get()
    {
        try
        {
            _logger.LogInformation("Obteniendo todos los alumnos");

            var alumnos = await _repositorio.Select();
            var alumnosDTO = _mapper.Map<List<AlumnoDTO>>(alumnos);

            return Ok(new ResponseDTO<List<AlumnoDTO>>
            {
                Success = true,
                Data = alumnosDTO,
                Message = "Alumnos obtenidos correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener alumnos");
            return StatusCode(500, new ResponseDTO<List<AlumnoDTO>>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // GET: api/alumno/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResponseDTO<AlumnoDTO>>> Get(int id)
    {
        try
        {
            _logger.LogInformation("Obteniendo alumno con ID: {Id}", id);

            var alumno = await _repositorio.SelectById(id);
            if (alumno == null)
            {
                _logger.LogWarning("Alumno con ID {Id} no encontrado", id);
                return NotFound(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = $"Alumno con ID {id} no encontrado"
                });
            }

            var alumnoDTO = _mapper.Map<AlumnoDTO>(alumno);

            return Ok(new ResponseDTO<AlumnoDTO>
            {
                Success = true,
                Data = alumnoDTO,
                Message = "Alumno obtenido correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener alumno con ID {Id}", id);
            return StatusCode(500, new ResponseDTO<AlumnoDTO>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // GET: api/alumno/GetByUsuario/5
    [HttpGet("GetByUsuario/{usuarioId:int}")]
    public async Task<ActionResult<ResponseDTO<AlumnoDTO>>> GetByUsuario(int usuarioId)
    {
        try
        {
            _logger.LogInformation("Obteniendo alumno por UsuarioId: {UsuarioId}", usuarioId);

            var alumno = await _repositorio.SelectByUsuarioId(usuarioId);
            if (alumno == null)
            {
                _logger.LogWarning("Alumno con UsuarioId {UsuarioId} no encontrado", usuarioId);
                return NotFound(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = $"Alumno con UsuarioId {usuarioId} no encontrado"
                });
            }

            var alumnoDTO = _mapper.Map<AlumnoDTO>(alumno);

            return Ok(new ResponseDTO<AlumnoDTO>
            {
                Success = true,
                Data = alumnoDTO,
                Message = "Alumno obtenido correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener alumno por UsuarioId {UsuarioId}", usuarioId);
            return StatusCode(500, new ResponseDTO<AlumnoDTO>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // GET: api/alumno/GetByCUIL/123456789
    [HttpGet("GetByCUIL/{cuil}")]
    public async Task<ActionResult<ResponseDTO<AlumnoDTO>>> GetByCUIL(string cuil)
    {
        try
        {
            _logger.LogInformation("Obteniendo alumno por CUIL: {CUIL}", cuil);

            var alumno = await _repositorio.SelectByCUIL(cuil);
            if (alumno == null)
            {
                _logger.LogWarning("Alumno con CUIL {CUIL} no encontrado", cuil);
                return NotFound(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = $"Alumno con CUIL {cuil} no encontrado"
                });
            }

            var alumnoDTO = _mapper.Map<AlumnoDTO>(alumno);

            return Ok(new ResponseDTO<AlumnoDTO>
            {
                Success = true,
                Data = alumnoDTO,
                Message = "Alumno obtenido correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener alumno por CUIL {CUIL}", cuil);
            return StatusCode(500, new ResponseDTO<AlumnoDTO>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // GET: api/alumno/asignatura/1
    [HttpGet("asignatura/{asignaturaId:int}")]
    public async Task<ActionResult<ResponseDTO<List<AlumnoDTO>>>> GetAlumnosByAsignatura(int asignaturaId)
    {
        try
        {
            _logger.LogInformation("Obteniendo alumnos por AsignaturaId: {AsignaturaId}", asignaturaId);

            // Necesitarás implementar este método en el repositorio
            // Por ahora, devolver todos los alumnos activos
            var alumnos = await _repositorio.Select();
            var alumnosDTO = _mapper.Map<List<AlumnoDTO>>(alumnos);

            return Ok(new ResponseDTO<List<AlumnoDTO>>
            {
                Success = true,
                Data = alumnosDTO,
                Message = "Alumnos obtenidos correctamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener alumnos por asignatura {AsignaturaId}", asignaturaId);
            return StatusCode(500, new ResponseDTO<List<AlumnoDTO>>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // GET: api/alumno/search/juan
    [HttpGet("search/{searchTerm}")]
    public async Task<ActionResult<ResponseDTO<List<AlumnoDTO>>>> SearchAlumnos(string searchTerm)
    {
        try
        {
            _logger.LogInformation("Buscando alumnos con término: {SearchTerm}", searchTerm);

            var alumnos = await _repositorio.Select();

            // Filtrar localmente (mejor implementar en repositorio)
            var filtered = alumnos.Where(a =>
                (a.Apellido != null && a.Apellido.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                (a.Nombre != null && a.Nombre.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                (a.CUIL != null && a.CUIL.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            var alumnosDTO = _mapper.Map<List<AlumnoDTO>>(filtered);

            return Ok(new ResponseDTO<List<AlumnoDTO>>
            {
                Success = true,
                Data = alumnosDTO,
                Message = "Búsqueda completada"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar alumnos con término {SearchTerm}", searchTerm);
            return StatusCode(500, new ResponseDTO<List<AlumnoDTO>>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // GET: api/alumno/existe/5
    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<ResponseDTO<bool>>> Existe(int id)
    {
        try
        {
            _logger.LogInformation("Verificando existencia de alumno ID: {Id}", id);

            var existe = await _repositorio.Existe(id);

            return Ok(new ResponseDTO<bool>
            {
                Success = true,
                Data = existe,
                Message = "Verificación completada"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al verificar existencia de alumno ID {Id}", id);
            return StatusCode(500, new ResponseDTO<bool>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // POST: api/alumno
    [HttpPost]
    public async Task<ActionResult<ResponseDTO<AlumnoDTO>>> Post([FromBody] AlumnoCreateDTO alumnoDTO)
    {
        try
        {
            _logger.LogInformation("Creando nuevo alumno");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Datos inválidos para crear alumno");
                return BadRequest(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = "Datos inválidos",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                        .ToList()
                });
            }

            var alumno = _mapper.Map<Alumno>(alumnoDTO);

            var id = await _repositorio.Insert(alumno);

            if (id > 0)
            {
                var alumnoCreado = await _repositorio.SelectById(id);
                var alumnoCreadoDTO = _mapper.Map<AlumnoDTO>(alumnoCreado);

                _logger.LogInformation("Alumno creado exitosamente con ID: {Id}", id);

                return CreatedAtAction(nameof(Get), new { id }, new ResponseDTO<AlumnoDTO>
                {
                    Success = true,
                    Data = alumnoCreadoDTO,
                    Message = "Alumno creado exitosamente"
                });
            }
            else
            {
                _logger.LogError("No se pudo crear el alumno");
                return BadRequest(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = "No se pudo crear el alumno"
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear alumno");
            return StatusCode(500, new ResponseDTO<AlumnoDTO>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // PUT: api/alumno/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ResponseDTO<AlumnoDTO>>> Put(int id, [FromBody] AlumnoUpdateDTO alumnoDTO)
    {
        try
        {
            _logger.LogInformation("Actualizando alumno ID: {Id}", id);

            if (id != alumnoDTO.Id)
            {
                _logger.LogWarning("ID no coincide para actualización");
                return BadRequest(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = "ID no coincide"
                });
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Datos inválidos para actualizar alumno");
                return BadRequest(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = "Datos inválidos",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                        .ToList()
                });
            }

            var alumnoExistente = await _repositorio.SelectById(id);
            if (alumnoExistente == null)
            {
                _logger.LogWarning("Alumno con ID {Id} no encontrado para actualizar", id);
                return NotFound(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = $"Alumno con ID {id} no encontrado"
                });
            }

            // Actualizar propiedades usando AutoMapper
            _mapper.Map(alumnoDTO, alumnoExistente);

            var actualizado = await _repositorio.Update(id, alumnoExistente);

            if (actualizado)
            {
                var alumnoActualizado = await _repositorio.SelectById(id);
                var alumnoActualizadoDTO = _mapper.Map<AlumnoDTO>(alumnoActualizado);

                _logger.LogInformation("Alumno ID {Id} actualizado exitosamente", id);

                return Ok(new ResponseDTO<AlumnoDTO>
                {
                    Success = true,
                    Data = alumnoActualizadoDTO,
                    Message = "Alumno actualizado exitosamente"
                });
            }
            else
            {
                _logger.LogError("No se pudo actualizar el alumno ID {Id}", id);
                return BadRequest(new ResponseDTO<AlumnoDTO>
                {
                    Success = false,
                    Message = "No se pudo actualizar el alumno"
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar alumno con ID {Id}", id);
            return StatusCode(500, new ResponseDTO<AlumnoDTO>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    // DELETE: api/alumno/5
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ResponseDTO<bool>>> Delete(int id)
    {
        try
        {
            _logger.LogInformation("Eliminando alumno ID: {Id}", id);

            var existe = await _repositorio.Existe(id);
            if (!existe)
            {
                _logger.LogWarning("Alumno con ID {Id} no existe para eliminar", id);
                return NotFound(new ResponseDTO<bool>
                {
                    Success = false,
                    Message = $"El alumno {id} no existe.",
                    Data = false
                });
            }

            var eliminado = await _repositorio.Delete(id);

            if (eliminado)
            {
                _logger.LogInformation("Alumno ID {Id} eliminado exitosamente", id);
                return Ok(new ResponseDTO<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Alumno eliminado exitosamente"
                });
            }
            else
            {
                _logger.LogError("No se pudo eliminar el alumno ID {Id}", id);
                return BadRequest(new ResponseDTO<bool>
                {
                    Success = false,
                    Data = false,
                    Message = "No se pudo eliminar el alumno"
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar alumno con ID {Id}", id);
            return StatusCode(500, new ResponseDTO<bool>
            {
                Success = false,
                Message = "Error interno del servidor",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}