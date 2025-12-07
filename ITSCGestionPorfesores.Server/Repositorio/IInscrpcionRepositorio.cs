using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IInscripcionRepositorio : IRepositorioGenerico<Inscripcion>
    {
        Task<Inscripcion?> SelectByAlumnoAndAsignatura(int alumnoId, int asignaturaId);
        Task<List<Inscripcion>> SelectByAlumnoId(int alumnoId);
        Task<List<Inscripcion>> SelectByAsignaturaId(int asignaturaId);
        Task<List<Inscripcion>> SelectByEstado(string estado);
    }
}
