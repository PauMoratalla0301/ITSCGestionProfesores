using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IAlumnoRepositorio : IRepositorioGenerico<Alumno>
    {
        Task<Alumno?> SelectByUsuarioId(int usuarioId);
        Task<Alumno?> SelectByCUIL(string cuil);
        Task<List<Alumno>> SelectByProvincia(string provincia);
    }
}
