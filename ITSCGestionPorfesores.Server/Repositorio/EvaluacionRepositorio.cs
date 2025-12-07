using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class EvaluacionRepositorio : RepositorioGenerico<Evaluacion>, IEvaluacionRepositorio
    {
        private readonly Context _context;

        public EvaluacionRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Evaluacion?> SelectByFolio(string folio)
        {
            return await _context.Evaluaciones
                .Include(e => e.TipoEvaluacion)
                .Include(e => e.Asignatura)
                .Include(e => e.Sede)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Folio == folio && x.Activo);
        }

        public async Task<List<Evaluacion>> SelectByAsignaturaId(int asignaturaId)
        {
            return await _context.Evaluaciones
                .Include(e => e.TipoEvaluacion)
                .AsNoTracking()
                .Where(x => x.AsignaturaId == asignaturaId && x.Activo)
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<List<Evaluacion>> SelectByTipoEvaluacionId(int tipoEvaluacionId)
        {
            return await _context.Evaluaciones
                .Include(e => e.Asignatura)
                .AsNoTracking()
                .Where(x => x.TipoEvaluacionId == tipoEvaluacionId && x.Activo)
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();
        }

        public async Task<List<Evaluacion>> SelectByFecha(DateTime fecha)
        {
            return await _context.Evaluaciones
                .Include(e => e.TipoEvaluacion)
                .Include(e => e.Asignatura)
                .AsNoTracking()
                .Where(x => x.Fecha.Date == fecha.Date && x.Activo)
                .ToListAsync();
        }

        public async Task<List<Evaluacion>> SelectBySedeId(int? sedeId)
        {
            return await _context.Evaluaciones
                .Include(e => e.TipoEvaluacion)
                .Include(e => e.Asignatura)
                .Include(e => e.Sede)
                .AsNoTracking()
                .Where(x => x.SedeId == sedeId && x.Activo)
                .ToListAsync();
        }
    }
}
