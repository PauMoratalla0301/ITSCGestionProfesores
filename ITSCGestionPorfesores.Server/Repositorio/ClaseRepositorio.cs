using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class ClaseRepositorio : RepositorioGenerico<Clase>, IClaseRepositorio
    {
        private readonly Context _context;

        public ClaseRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Clase>> SelectByAsignaturaId(int asignaturaId)
        {
            return await _context.Clases
                .Include(c => c.Asignatura)
                .Include(c => c.Profesor)
                .AsNoTracking()
                .Where(x => x.AsignaturaId == asignaturaId && x.Activo)
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<List<Clase>> SelectByProfesorId(int profesorId)
        {
            return await _context.Clases
                .Include(c => c.Asignatura)
                .AsNoTracking()
                .Where(x => x.ProfesorId == profesorId && x.Activo)
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<List<Clase>> SelectByFecha(DateTime fecha)
        {
            return await _context.Clases
                .Include(c => c.Asignatura)
                .Include(c => c.Profesor)
                .AsNoTracking()
                .Where(x => x.Fecha.Date == fecha.Date && x.Activo)
                .ToListAsync();
        }

        public async Task<Clase?> SelectByFolio(int? folio)
        {
            return await _context.Clases
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Folio == folio && x.Activo);
        }
    }
}
