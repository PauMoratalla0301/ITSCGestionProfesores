using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IEvaluacionFinalRepositorio : IRepositorioGenerico<EvaluacionFinal>
    {
        Task<EvaluacionFinal?> SelectByEvaluacionId(int evaluacionId);
        Task<List<EvaluacionFinal>> SelectByPresidenteMesa(string presidente);
        Task<List<EvaluacionFinal>> SelectByNumeroActa(string numeroActa);
    }
}
