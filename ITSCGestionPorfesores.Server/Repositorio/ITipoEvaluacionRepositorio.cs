using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface ITipoEvaluacionRepositorio : IRepositorioGenerico<TipoEvaluacion>
    {
        Task<TipoEvaluacion?> SelectByNombre(string nombre);
        Task<List<TipoEvaluacion>> SelectByPeso(decimal peso);
    }

}
