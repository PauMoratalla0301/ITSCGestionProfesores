using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;

namespace ITSCGestionProfesores.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfesorController : ControllerBase
    {
        private readonly IProfesorRepositorio _repositorio;
        private readonly IMapper _mapper;

        public ProfesorController(IProfesorRepositorio repositorio, IMapper mapper)
        {
            _repositorio = repositorio;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<Profesor>>> Get()
        {
            return await _repositorio.Select();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Profesor>> Get(int id)
        {
            Profesor? profesor = await _repositorio.SelectById(id);
            if (profesor == null)
            {
                return NotFound();
            }
            return profesor;
        }

        [HttpGet("GetByUsuario/{usuarioId:int}")]
        public async Task<ActionResult<Profesor>> GetByUsuario(int usuarioId)
        {
            Profesor? profesor = await _repositorio.SelectByUsuarioId(usuarioId);
            if (profesor == null)
            {
                return NotFound();
            }
            return profesor;
        }

        [HttpGet("GetByLegajo/{legajo}")]
        public async Task<ActionResult<Profesor>> GetByLegajo(string legajo)
        {
            Profesor? profesor = await _repositorio.SelectByLegajo(legajo);
            if (profesor == null)
            {
                return NotFound();
            }
            return profesor;
        }

        [HttpGet("existe/{id:int}")]
        public async Task<ActionResult<bool>> Existe(int id)
        {
            var existe = await _repositorio.Existe(id);
            return existe;
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(CrearProfesorDTO entidadDTO)
        {
            try
            {
                Profesor entidad = _mapper.Map<Profesor>(entidadDTO);
                return await _repositorio.Insert(entidad);
            }
            catch (Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromBody] Profesor entidad)
        {
            if (id != entidad.Id)
            {
                return BadRequest("Datos Incorrectos");
            }
            var profesor = await _repositorio.SelectById(id);

            if (profesor == null)
            {
                return NotFound("No existe el profesor buscado.");
            }

            profesor.Especialidad = entidad.Especialidad;
            profesor.Legajo = entidad.Legajo;
            profesor.FechaIngreso = entidad.FechaIngreso;
            profesor.Telefono = entidad.Telefono;
            profesor.EmailInstitucional = entidad.EmailInstitucional;
            profesor.Activo = entidad.Activo;

            try
            {
                await _repositorio.Update(id, profesor);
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
                return NotFound($"El profesor {id} no existe.");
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
}