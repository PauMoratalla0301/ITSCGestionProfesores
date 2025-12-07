using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IEvaluacionFinalServicio : IServicioBase<EvaluacionFinalDTO>
    {
        Task<HttpRespuesta<EvaluacionFinalDTO>> GetByEvaluacionId(int evaluacionId);
        Task<HttpRespuesta<List<EvaluacionFinalDTO>>> GetByPresidenteMesa(string presidente);
        Task<HttpRespuesta<List<EvaluacionFinalDTO>>> GetByNumeroActa(string numeroActa);
    }
}