using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IEvaluacionRepositorio : IRepositorioGenerico<Evaluacion>
    {
        Task<Evaluacion?> SelectByFolio(string folio);
        Task<List<Evaluacion>> SelectByAsignaturaId(int asignaturaId);
        Task<List<Evaluacion>> SelectByTipoEvaluacionId(int tipoEvaluacionId);
        Task<List<Evaluacion>> SelectByFecha(DateTime fecha);
        Task<List<Evaluacion>> SelectBySedeId(int? sedeId);
    }
}
