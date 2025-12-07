using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;

namespace ITSCGestionProfesores.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AsignaturaController : ControllerBase
    {
        private readonly IAsignaturaRepositorio _repositorio;
        private readonly IMapper _mapper;

        public AsignaturaController(IAsignaturaRepositorio repositorio, IMapper mapper)
        {
            _repositorio = repositorio;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<Asignatura>>> Get()
        {
            return await _repositorio.Select();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Asignatura>> Get(int id)
        {
            Asignatura? asignatura = await _repositorio.SelectById(id);
            if (asignatura == null)
            {
                return NotFound();
            }
            return asignatura;
        }

        [HttpGet("GetByCodigo/{codigo}")]
        public async Task<ActionResult<Asignatura>> GetByCodigo(string codigo)
        {
            Asignatura? asignatura = await _repositorio.SelectByCodigo(codigo);
            if (asignatura == null)
            {
                return NotFound();
            }
            return asignatura;
        }

        [HttpGet("GetByProfesor/{profesorId:int}")]
        public async Task<ActionResult<List<Asignatura>>> GetByProfesor(int profesorId)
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
        public async Task<ActionResult<int>> Post(CrearAsignaturaDTO entidadDTO)
        {
            try
            {
                Asignatura entidad = _mapper.Map<Asignatura>(entidadDTO);
                return await _repositorio.Insert(entidad);
            }
            catch (Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromBody] Asignatura entidad)
        {
            if (id != entidad.Id)
            {
                return BadRequest("Datos Incorrectos");
            }
            var asignatura = await _repositorio.SelectById(id);

            if (asignatura == null)
            {
                return NotFound("No existe la asignatura buscada.");
            }

            asignatura.Nombre = entidad.Nombre;
            asignatura.Codigo = entidad.Codigo;
            asignatura.CargaHoraria = entidad.CargaHoraria;
            asignatura.Descripcion = entidad.Descripcion;
            asignatura.ProfesorId = entidad.ProfesorId;
            asignatura.Activo = entidad.Activo;

            try
            {
                await _repositorio.Update(id, asignatura);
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
                return NotFound($"La asignatura {id} no existe.");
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