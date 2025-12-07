using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface ILibroTemaRepositorio : IRepositorioGenerico<LibroTema>
    {
        Task<LibroTema?> SelectByClaseId(int claseId);
        Task<List<LibroTema>> SelectByFechaRegistro(DateTime fecha);
    }
}
