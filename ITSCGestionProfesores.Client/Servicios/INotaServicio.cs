using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface INotaServicio : IServicioBase<NotaDTO>
    {
        Task<HttpRespuesta<List<NotaDTO>>> GetByAlumnoId(int alumnoId);
        Task<HttpRespuesta<List<NotaDTO>>> GetByEvaluacionId(int evaluacionId);
        Task<HttpRespuesta<List<NotaDTO>>> GetByEsTrabajoPractico(bool esTrabajoPractico);
        Task<HttpRespuesta<List<NotaDTO>>> GetByAlumnoAndEvaluacion(int alumnoId, int evaluacionId);
    }
}