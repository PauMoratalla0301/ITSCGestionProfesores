using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IProfesorRepositorio : IRepositorioGenerico<Profesor>
    {
        Task<Profesor?> SelectByUsuarioId(int usuarioId);
        Task<Profesor?> SelectByLegajo(string legajo);
        Task<List<Profesor>> SelectByEspecialidad(string especialidad);
    }

}