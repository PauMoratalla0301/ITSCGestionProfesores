using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IProfesorServicio : IServicioBase<ProfesorDTO>
    {
        Task<HttpRespuesta<ProfesorDTO>> GetByUsuarioId(int usuarioId);
        Task<HttpRespuesta<ProfesorDTO>> GetByLegajo(string legajo);
        Task<HttpRespuesta<List<ProfesorDTO>>> GetByEspecialidad(string especialidad);
        Task<List<ProfesorDTO>> GetProfesores();
        Task<ProfesorDTO> GetProfesor(int id);
    }
}