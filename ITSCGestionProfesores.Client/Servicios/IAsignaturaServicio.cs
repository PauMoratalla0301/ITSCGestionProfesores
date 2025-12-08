using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public interface IAsignaturaService
    {
        Task<List<AsignaturaDTO>> GetAsignaturas();
        Task<AsignaturaDTO> GetAsignatura(int id);
        Task<List<AsignaturaDTO>> GetAsignaturasByProfesor(int profesorId);
    }
}