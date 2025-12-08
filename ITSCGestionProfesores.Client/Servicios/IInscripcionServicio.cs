using ITSCGestionProfesores.Shared;
using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IInscripcionServicio : IServicioBase<InscripcionDTO>
    {
        Task<HttpRespuesta<InscripcionDTO>> GetByAlumnoAndAsignatura(int alumnoId, int asignaturaId);
        Task<HttpRespuesta<List<InscripcionDTO>>> GetByAlumnoId(int alumnoId);
        Task<HttpRespuesta<List<InscripcionDTO>>> GetByAsignaturaId(int asignaturaId);
        Task<HttpRespuesta<List<InscripcionDTO>>> GetByEstado(string estado);
    }
}