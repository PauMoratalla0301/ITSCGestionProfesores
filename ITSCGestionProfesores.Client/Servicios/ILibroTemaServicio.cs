using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface ILibroTemaServicio : IServicioBase<LibroTemaDTO>
    {
        Task<HttpRespuesta<LibroTemaDTO>> GetByClaseId(int claseId);
        Task<HttpRespuesta<List<LibroTemaDTO>>> GetByFechaRegistro(DateTime fecha);
    }
}