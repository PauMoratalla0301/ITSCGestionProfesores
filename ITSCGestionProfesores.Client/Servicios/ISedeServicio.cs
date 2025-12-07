using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface ISedeServicio : IServicioBase<SedeDTO>
    {
        Task<HttpRespuesta<SedeDTO>> GetByNombre(string nombre);
        Task<HttpRespuesta<List<SedeDTO>>> GetByResponsable(string responsable);
    }
}