using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class TipoEvaluacionRepositorio : RepositorioGenerico<TipoEvaluacion>, ITipoEvaluacionRepositorio
    {
        private readonly Context _context;

        public TipoEvaluacionRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<TipoEvaluacion?> SelectByNombre(string nombre)
        {
            return await _context.TiposEvaluacion
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Nombre == nombre && x.Activo);
        }

        public async Task<List<TipoEvaluacion>> SelectByPeso(decimal peso)
        {
            return await _context.TiposEvaluacion
                .AsNoTracking()
                .Where(x => x.Peso == peso && x.Activo)
                .ToListAsync();
        }
    }
}
