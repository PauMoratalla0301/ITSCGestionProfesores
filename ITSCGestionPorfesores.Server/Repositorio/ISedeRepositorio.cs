using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface ISedeRepositorio : IRepositorioGenerico<Sede>
    {
        Task<Sede?> SelectByNombre(string nombre);
        Task<List<Sede>> SelectByResponsable(string responsable);
    }
}
