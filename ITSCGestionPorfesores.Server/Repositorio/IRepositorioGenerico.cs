using ITSCGestionProfesores.BD.Data;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IRepositorioGenerico<E> where E : class, IEntityBase
    {
        Task<bool> Existe(int id);
        Task<List<E>> Select();
        Task<E?> SelectById(int id);
        Task<int> Insert(E entidad);
        Task<bool> Update(int id, E entidad);
        Task<bool> Delete(int id);
    }
}