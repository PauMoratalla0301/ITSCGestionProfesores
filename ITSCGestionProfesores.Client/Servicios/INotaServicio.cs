using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public interface INotaService
    {
        Task<List<NotaDTO>> GetNotas();
        Task<NotaDTO> GetNota(int id);
        Task<ResponseDTO<NotaDTO>> CreateNota(NotaCreateDTO nota);
        Task<ResponseDTO<NotaDTO>> UpdateNota(int id, NotaUpdateDTO nota);
        Task<bool> DeleteNota(int id);
        Task<List<NotaDTO>> GetNotasByAlumno(int alumnoId);
        Task<List<NotaDTO>> GetNotasByAsignatura(int asignaturaId);
        Task<List<NotaDTO>> GetNotasByEvaluacion(int evaluacionId);
        Task<List<NotaDTO>> GetNotasByAlumnoAsignatura(int alumnoId, int asignaturaId);
        Task<ResponseDTO<NotaDTO>> CreateOrUpdateNota(NotaCreateDTO nota);
    }
}