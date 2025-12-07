using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IAsignaturaServicio : IServicioBase<AsignaturaDTO>
    {
        Task<HttpRespuesta<AsignaturaDTO>> GetByCodigo(string codigo);
        Task<HttpRespuesta<List<AsignaturaDTO>>> GetByProfesorId(int profesorId);
        Task<HttpRespuesta<List<AsignaturaDTO>>> GetByCargaHoraria(int cargaHoraria);
    }
}