using AutoMapper;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Server.Repositorio;
using ITSCGestionProfesores.Shared.DTO;
using Microsoft.AspNetCore.Mvc;

public class ProfesorController : ControllerBase
{
    private readonly IProfesorRepositorio _repo;
    private readonly IMapper _mapper;

    public ProfesorController(IProfesorRepositorio repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Post(CrearProfesorDTO crearDTO)
    {
        var profesor = _mapper.Map<Profesor>(crearDTO);
        var id = await _repo.Insert(profesor);
        return Ok(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProfesorDTO>> Get(int id)
    {
        var profesor = await _repo.SelectById(id);
        if (profesor == null)
        {
            return NotFound();
        }
        var profesorDTO = _mapper.Map<ProfesorDTO>(profesor);
        return Ok(profesorDTO);
    }
}
