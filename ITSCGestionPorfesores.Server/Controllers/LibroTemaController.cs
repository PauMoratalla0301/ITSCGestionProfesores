using Microsoft.AspNetCore.Mvc;
using ITSCGestionProfesores.BD.Data.Entity;
using ITSCGestionProfesores.Shared.DTO;
using AutoMapper;
using ITSCGestionProfesores.Server.Repositorio;

namespace ITSCGestionProfesores.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibroTemaController : ControllerBase
    {
        private readonly ILibroTemaRepositorio _repositorio;
        private readonly IMapper _mapper;

        public LibroTemaController(ILibroTemaRepositorio repositorio, IMapper mapper)
        {
            _repositorio = repositorio;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<LibroTema>>> Get()
        {
            return await _repositorio.Select();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LibroTema>> Get(int id)
        {
            LibroTema? libroTema = await _repositorio.SelectById(id);
            if (libroTema == null)
            {
                return NotFound();
            }
            return libroTema;
        }

        [HttpGet("GetByClase/{claseId:int}")]
        public async Task<ActionResult<LibroTema>> GetByClase(int claseId)
        {
            LibroTema? libroTema = await _repositorio.SelectByClaseId(claseId);
            if (libroTema == null)
            {
                return NotFound();
            }
            return libroTema;
        }

        [HttpGet("existe/{id:int}")]
        public async Task<ActionResult<bool>> Existe(int id)
        {
            var existe = await _repositorio.Existe(id);
            return existe;
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(CrearLibroTemaDTO entidadDTO)
        {
            try
            {
                LibroTema entidad = _mapper.Map<LibroTema>(entidadDTO);
                return await _repositorio.Insert(entidad);
            }
            catch (Exception err)
            {
                return BadRequest(err.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromBody] LibroTema entidad)
        {
            if (id != entidad.Id)
            {
                return BadRequest("Datos Incorrectos");
            }
            var libroTema = await _repositorio.SelectById(id);

            if (libroTema == null)
            {
                return NotFound("No existe el libro de temas buscado.");
            }

            libroTema.TemasAbordados = entidad.TemasAbordados;
            libroTema.ActividadesRealizadas = entidad.ActividadesRealizadas;
            libroTema.MaterialUtilizado = entidad.MaterialUtilizado;
            libroTema.TareaAsignada = entidad.TareaAsignada;
            libroTema.ClaseId = entidad.ClaseId;
            libroTema.Activo = entidad.Activo;

            try
            {
                await _repositorio.Update(id, libroTema);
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
                return NotFound($"El libro de temas {id} no existe.");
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
