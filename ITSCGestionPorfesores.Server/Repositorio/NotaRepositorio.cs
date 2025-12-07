using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class NotaRepositorio : RepositorioGenerico<Nota>, INotaRepositorio
    {
        private readonly Context _context;

        public NotaRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Nota>> SelectByAlumnoId(int alumnoId)
        {
            return await _context.Notas
                .Include(n => n.Evaluacion)
                    .ThenInclude(e => e!.Asignatura)
                .Include(n => n.Evaluacion)
                    .ThenInclude(e => e!.TipoEvaluacion)
                .AsNoTracking()
                .Where(x => x.AlumnoId == alumnoId && x.Activo)
                .OrderByDescending(x => x.FechaRegistro)
                .ToListAsync();
        }

        public async Task<List<Nota>> SelectByEvaluacionId(int evaluacionId)
        {
            return await _context.Notas
                .Include(n => n.Alumno)
                .AsNoTracking()
                .Where(x => x.EvaluacionId == evaluacionId && x.Activo)
                .OrderBy(n => n.Alumno!.Apellido)
                .ThenBy(n => n.Alumno!.Nombre)
                .ToListAsync();
        }

        public async Task<List<Nota>> SelectByEsTrabajoPractico(bool esTrabajoPractico)
        {
            return await _context.Notas
                .Include(n => n.Alumno)
                .Include(n => n.Evaluacion)
                .AsNoTracking()
                .Where(x => x.EsTrabajoPractico == esTrabajoPractico && x.Activo)
                .ToListAsync();
        }

        public async Task<List<Nota>> SelectByAlumnoAndEvaluacion(int alumnoId, int evaluacionId)
        {
            return await _context.Notas
                .Include(n => n.Alumno)
                .Include(n => n.Evaluacion)
                .AsNoTracking()
                .Where(x => x.AlumnoId == alumnoId &&
                           x.EvaluacionId == evaluacionId &&
                           x.Activo)
                .ToListAsync();
        }
    }
}
