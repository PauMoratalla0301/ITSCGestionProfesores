using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class AsignaturaRepositorio : RepositorioGenerico<Asignatura>, IAsignaturaRepositorio
    {
        private readonly Context _context;

        public AsignaturaRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Asignatura?> SelectByCodigo(string codigo)
        {
            return await _context.Asignaturas
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Codigo == codigo && x.Activo);
        }

        public async Task<List<Asignatura>> SelectByProfesorId(int profesorId)
        {
            return await _context.Asignaturas
                .Include(a => a.Profesor)
                .AsNoTracking()
                .Where(x => x.ProfesorId == profesorId && x.Activo)
                .ToListAsync();
        }

        public async Task<List<Asignatura>> SelectByCargaHoraria(int cargaHoraria)
        {
            return await _context.Asignaturas
                .AsNoTracking()
                .Where(x => x.CargaHoraria == cargaHoraria && x.Activo)
                .ToListAsync();
        }

        public async Task SelectByProfesor(int profesorId)
        {
            await SelectByProfesorId(profesorId);
        }
    }
}
