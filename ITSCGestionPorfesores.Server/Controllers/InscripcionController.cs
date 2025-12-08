using AutoMapper;
using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class InscripcionController : ControllerBase
{
    private readonly IInscripcionRepositorio _repositorio;
    private readonly IMapper _mapper;
    private readonly Context _context;

    public InscripcionController(IInscripcionRepositorio repositorio, IMapper mapper, Context context)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _context = context;
    }

    [HttpGet("asignatura/{asignaturaId}/alumnos")]
    public async Task<ActionResult<IEnumerable<AlumnoDTO>>> GetAlumnosByAsignatura(int asignaturaId)
    {
        try
        {
            Console.WriteLine($"🔍 [SERVER] Buscando alumnos para asignaturaId: {asignaturaId}");

            // Buscar la asignatura con sus inscripciones y alumnos
            var asignatura = await _context.Asignaturas
                .Include(a => a.Inscripciones)
                    .ThenInclude(i => i.Alumno)
                .FirstOrDefaultAsync(a => a.Id == asignaturaId);

            if (asignatura == null)
            {
                Console.WriteLine($"❌ [SERVER] Asignatura no encontrada: {asignaturaId}");
                return NotFound(new { message = "Asignatura no encontrada" });
            }

            Console.WriteLine($"✅ [SERVER] Asignatura encontrada: {asignatura.Nombre}");
            Console.WriteLine($"✅ [SERVER] Inscripciones encontradas: {asignatura.Inscripciones?.Count ?? 0}");

            // Mapear alumnos a DTOs
            var alumnosDTO = asignatura.Inscripciones
                .Where(i => i.Alumno != null)
                .Select(i => new AlumnoDTO
                {
                    Id = i.Alumno.Id,
                    CUIL = i.Alumno.CUIL,
                    Apellido = i.Alumno.Apellido,
                    Nombre = i.Alumno.Nombre,
                    Edad = i.Alumno.Edad,
                    Sexo = i.Alumno.Sexo,
                    Provincia = i.Alumno.Provincia,
                    FechaNacimiento = i.Alumno.FechaNacimiento
                })
                .ToList();

            Console.WriteLine($"✅ [SERVER] Alumnos mapeados: {alumnosDTO.Count}");
            return Ok(alumnosDTO);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ [SERVER ERROR] GetAlumnosByAsignatura: {ex.Message}");
            Console.WriteLine($"❌ [SERVER STACK] {ex.StackTrace}");
            return StatusCode(500, new { message = $"Error interno del servidor: {ex.Message}" });
        }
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