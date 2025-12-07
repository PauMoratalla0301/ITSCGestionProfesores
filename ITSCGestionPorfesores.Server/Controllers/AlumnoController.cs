using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;

[ApiController]
[Route("api/[controller]")]
public class AlumnoController : ControllerBase
{
    private readonly IAlumnoRepositorio _repositorio;
    private readonly IMapper _mapper;

    public AlumnoController(IAlumnoRepositorio repositorio, IMapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<List<Alumno>>> Get()
    {
        return await _repositorio.Select();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Alumno>> Get(int id)
    {
        Alumno? alumno = await _repositorio.SelectById(id);
        if (alumno == null)
        {
            return NotFound();
        }
        return alumno;
    }

    [HttpGet("GetByUsuario/{usuarioId:int}")]
    public async Task<ActionResult<Alumno>> GetByUsuario(int usuarioId)
    {
        Alumno? alumno = await _repositorio.SelectByUsuarioId(usuarioId);
        if (alumno == null)
        {
            return NotFound();
        }
        return alumno;
    }

    [HttpGet("GetByCUIL/{cuil}")]
    public async Task<ActionResult<Alumno>> GetByCUIL(string cuil)
    {
        Alumno? alumno = await _repositorio.SelectByCUIL(cuil);
        if (alumno == null)
        {
            return NotFound();
        }
        return alumno;
    }

    [HttpGet("existe/{id:int}")]
    public async Task<ActionResult<bool>> Existe(int id)
    {
        var existe = await _repositorio.Existe(id);
        return existe;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearAlumnoDTO entidadDTO)
    {
        try
        {
            Alumno entidad = _mapper.Map<Alumno>(entidadDTO);
            return await _repositorio.Insert(entidad);
        }
        catch (Exception err)
        {
            return BadRequest(err.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, [FromBody] Alumno entidad)
    {
        if (id != entidad.Id)
        {
            return BadRequest("Datos Incorrectos");
        }
        var alumno = await _repositorio.SelectById(id);

        if (alumno == null)
        {
            return NotFound("No existe el alumno buscado.");
        }

        alumno.Sexo = entidad.Sexo;
        alumno.FechaNacimiento = entidad.FechaNacimiento;
        alumno.Edad = entidad.Edad;
        alumno.CUIL = entidad.CUIL;
        alumno.Pais = entidad.Pais;
        alumno.Provincia = entidad.Provincia;
        alumno.Departamento = entidad.Departamento;
        alumno.TituloBase = entidad.TituloBase;
        alumno.Activo = entidad.Activo;

        try
        {
            await _repositorio.Update(id, alumno);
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
            return NotFound($"El alumno {id} no existe.");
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