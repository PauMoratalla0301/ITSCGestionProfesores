using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IClaseServicio : IServicioBase<ClaseDTO>
    {
        Task<HttpRespuesta<List<ClaseDTO>>> GetByAsignaturaId(int asignaturaId);
        Task<HttpRespuesta<List<ClaseDTO>>> GetByProfesorId(int profesorId);
        Task<HttpRespuesta<List<ClaseDTO>>> GetByFecha(DateTime fecha);
        Task<HttpRespuesta<ClaseDTO>> GetByFolio(int? folio);
    }
}