using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IAsistenciaServicio : IServicioBase<AsistenciaDTO>
    {
        Task<HttpRespuesta<List<AsistenciaDTO>>> GetByAlumnoId(int alumnoId);
        Task<HttpRespuesta<List<AsistenciaDTO>>> GetByClaseId(int claseId);
        Task<HttpRespuesta<List<AsistenciaDTO>>> GetByEstado(string estado);
        Task<HttpRespuesta<List<AsistenciaDTO>>> GetByAlumnoAndClase(int alumnoId, int claseId);
    }
}