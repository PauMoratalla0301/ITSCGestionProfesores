using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class EvaluacionFinalRepositorio : RepositorioGenerico<EvaluacionFinal>, IEvaluacionFinalRepositorio
    {
        private readonly Context _context;

        public EvaluacionFinalRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<EvaluacionFinal?> SelectByEvaluacionId(int evaluacionId)
        {
            return await _context.EvaluacionesFinales
                .Include(ef => ef.Evaluacion)
                    .ThenInclude(e => e!.Asignatura)
                .Include(ef => ef.Evaluacion)
                    .ThenInclude(e => e!.Sede)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EvaluacionId == evaluacionId && x.Activo);
        }

        public async Task<List<EvaluacionFinal>> SelectByPresidenteMesa(string presidente)
        {
            return await _context.EvaluacionesFinales
                .Include(ef => ef.Evaluacion)
                .AsNoTracking()
                .Where(x => x.PresidenteMesa == presidente && x.Activo)
                .ToListAsync();
        }

        public async Task<List<EvaluacionFinal>> SelectByNumeroActa(string numeroActa)
        {
            return await _context.EvaluacionesFinales
                .Include(ef => ef.Evaluacion)
                .AsNoTracking()
                .Where(x => x.NumeroActa == numeroActa && x.Activo)
                .ToListAsync();
        }
    }
}
