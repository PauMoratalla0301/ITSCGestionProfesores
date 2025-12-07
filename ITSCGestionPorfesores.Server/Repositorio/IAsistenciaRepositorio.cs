using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IAsistenciaRepositorio : IRepositorioGenerico<Asistencia>
    {
        Task<List<Asistencia>> SelectByAlumnoId(int alumnoId);
        Task<List<Asistencia>> SelectByClaseId(int claseId);
        Task<List<Asistencia>> SelectByEstado(string estado);
        Task<List<Asistencia>> SelectByAlumnoAndClase(int alumnoId, int claseId);
    }
}
