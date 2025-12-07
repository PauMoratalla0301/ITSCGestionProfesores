using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class AsistenciaRepositorio : RepositorioGenerico<Asistencia>, IAsistenciaRepositorio
    {
        private readonly Context _context;

        public AsistenciaRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Asistencia>> SelectByAlumnoId(int alumnoId)
        {
            return await _context.Asistencias
                .Include(a => a.Alumno)
                .Include(a => a.Clase)
                    .ThenInclude(c => c!.Asignatura)
                .AsNoTracking()
                .Where(x => x.AlumnoId == alumnoId && x.Activo)
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<List<Asistencia>> SelectByClaseId(int claseId)
        {
            return await _context.Asistencias
                .Include(a => a.Alumno)
                .AsNoTracking()
                .Where(x => x.ClaseId == claseId && x.Activo)
                .ToListAsync();
        }

        public async Task<List<Asistencia>> SelectByEstado(string estado)
        {
            return await _context.Asistencias
                .Include(a => a.Alumno)
                .Include(a => a.Clase)
                .AsNoTracking()
                .Where(x => x.Estado == estado && x.Activo)
                .ToListAsync();
        }

        public async Task<List<Asistencia>> SelectByAlumnoAndClase(int alumnoId, int claseId)
        {
            return await _context.Asistencias
                .AsNoTracking()
                .Where(x => x.AlumnoId == alumnoId && x.ClaseId == claseId && x.Activo)
                .ToListAsync();
        }
    }
}
