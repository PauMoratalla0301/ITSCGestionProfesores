using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IEvaluacionServicio : IServicioBase<EvaluacionDTO>
    {
        Task<HttpRespuesta<EvaluacionDTO>> GetByFolio(string folio);
        Task<HttpRespuesta<List<EvaluacionDTO>>> GetByAsignaturaId(int asignaturaId);
        Task<HttpRespuesta<List<EvaluacionDTO>>> GetByTipoEvaluacionId(int tipoEvaluacionId);
        Task<HttpRespuesta<List<EvaluacionDTO>>> GetByFecha(DateTime fecha);
        Task<HttpRespuesta<List<EvaluacionDTO>>> GetBySedeId(int? sedeId);
    }
}