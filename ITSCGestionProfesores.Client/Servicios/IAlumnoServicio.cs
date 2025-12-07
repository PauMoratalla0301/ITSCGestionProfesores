using ITSCGestionProfesores.Shared.DTO;

namespace ITSCGestionProfesores.Client.Servicios
{
    public interface IAlumnoServicio : IServicioBase<AlumnoDTO>
    {
        Task<HttpRespuesta<AlumnoDTO>> GetByUsuarioId(int usuarioId);
        Task<HttpRespuesta<AlumnoDTO>> GetByCUIL(string cuil);
        Task<HttpRespuesta<List<AlumnoDTO>>> GetByProvincia(string provincia);
        Task<HttpRespuesta<List<AlumnoDTO>>> GetByPais(string pais);
    }
}
