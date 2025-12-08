using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Services
{
    public interface IEvaluacionService
    {
        Task<List<EvaluacionDTO>> GetEvaluaciones();
        Task<EvaluacionDTO> GetEvaluacion(int id);
        Task<List<EvaluacionDTO>> GetEvaluacionesByAsignatura(int asignaturaId);
        Task<List<EvaluacionDTO>> GetEvaluacionesByTipo(int tipoEvaluacionId);
        Task<List<TipoEvaluacionDTO>> GetTiposEvaluacion();
    }
}