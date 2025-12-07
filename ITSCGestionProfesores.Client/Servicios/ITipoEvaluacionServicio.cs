using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface ITipoEvaluacionServicio : IServicioBase<TipoEvaluacionDTO>
    {
        Task<HttpRespuesta<TipoEvaluacionDTO>> GetByNombre(string nombre);
        Task<HttpRespuesta<List<TipoEvaluacionDTO>>> GetByPeso(decimal peso);
    }
}