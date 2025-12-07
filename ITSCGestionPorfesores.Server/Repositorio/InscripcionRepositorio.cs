using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class InscripcionRepositorio : RepositorioGenerico<Inscripcion>, IInscripcionRepositorio
    {
        private readonly Context _context;

        public InscripcionRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Inscripcion?> SelectByAlumnoAndAsignatura(int alumnoId, int asignaturaId)
        {
            return await _context.Inscripciones
                .Include(i => i.Alumno)
                .Include(i => i.Asignatura)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.AlumnoId == alumnoId &&
                                         x.AsignaturaId == asignaturaId &&
                                         x.Activo);
        }

        public async Task<List<Inscripcion>> SelectByAlumnoId(int alumnoId)
        {
            return await _context.Inscripciones
                .Include(i => i.Asignatura)
                    .ThenInclude(a => a!.Profesor)
                .AsNoTracking()
                .Where(x => x.AlumnoId == alumnoId && x.Activo)
                .ToListAsync();
        }

        public async Task<List<Inscripcion>> SelectByAsignaturaId(int asignaturaId)
        {
            return await _context.Inscripciones
                .Include(i => i.Alumno)
                .AsNoTracking()
                .Where(x => x.AsignaturaId == asignaturaId && x.Activo)
                .OrderBy(i => i.Alumno!.Apellido)
                .ThenBy(i => i.Alumno!.Nombre)
                .ToListAsync();
        }

        public async Task<List<Inscripcion>> SelectByEstado(string estado)
        {
            return await _context.Inscripciones
                .Include(i => i.Alumno)
                .Include(i => i.Asignatura)
                .AsNoTracking()
                .Where(x => x.Estado == estado && x.Activo)
                .ToListAsync();
        }
    }
}
