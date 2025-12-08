using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public interface IAsistenciaService
    {
        Task<List<AsistenciaDTO>> GetAsistencias();
        Task<AsistenciaDTO> GetAsistencia(int id);
        Task<ResponseDTO<AsistenciaDTO>> CreateAsistencia(AsistenciaCreateDTO asistencia);
        Task<ResponseDTO<AsistenciaDTO>> UpdateAsistencia(int id, AsistenciaUpdateDTO asistencia);
        Task<bool> DeleteAsistencia(int id);
        Task<List<AsistenciaDTO>> GetAsistenciasByClase(int claseId);
        Task<List<AsistenciaDTO>> GetAsistenciasByAlumno(int alumnoId);
        Task<ResponseDTO<List<AsistenciaDTO>>> CreateMultipleAsistencias(List<AsistenciaCreateDTO> asistencias);
    }
}