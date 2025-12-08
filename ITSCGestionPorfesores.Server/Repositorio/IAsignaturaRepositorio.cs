using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IAsignaturaRepositorio : IRepositorioGenerico<Asignatura>
    {
        Task<Asignatura?> SelectByCodigo(string codigo);
        Task<List<Asignatura>> SelectByProfesorId(int profesorId);
        Task<List<Asignatura>> SelectByCargaHoraria(int cargaHoraria);
        Task SelectByProfesor(int profesorId);
    }
}
