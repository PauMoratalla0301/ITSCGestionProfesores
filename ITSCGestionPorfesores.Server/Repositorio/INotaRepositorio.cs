using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface INotaRepositorio : IRepositorioGenerico<Nota>
    {
        Task<List<Nota>> SelectByAlumnoId(int alumnoId);
        Task<List<Nota>> SelectByEvaluacionId(int evaluacionId);
        Task<List<Nota>> SelectByEsTrabajoPractico(bool esTrabajoPractico);
        Task<List<Nota>> SelectByAlumnoAndEvaluacion(int alumnoId, int evaluacionId);
    }
}
