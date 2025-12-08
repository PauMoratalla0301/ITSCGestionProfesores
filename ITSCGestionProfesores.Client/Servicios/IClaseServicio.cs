using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public interface IClaseService
    {
        Task<List<ClaseDTO>> GetClases();
        Task<ClaseDTO> GetClase(int id);
        Task<List<ClaseDTO>> GetClasesByAsignatura(int asignaturaId);
        Task<List<ClaseDTO>> GetClasesByFecha(DateTime fecha);
        Task<List<ClaseDTO>> GetClasesByProfesor(int profesorId);
    }
}