using ITSCGestionProfesores.BD.Data.Entity;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public interface IClaseRepositorio : IRepositorioGenerico<Clase>
    {
        Task<List<Clase>> SelectByAsignaturaId(int asignaturaId);
        Task<List<Clase>> SelectByProfesorId(int profesorId);
        Task<List<Clase>> SelectByFecha(DateTime fecha);
        Task<Clase?> SelectByFolio(int? folio);
    }
}
