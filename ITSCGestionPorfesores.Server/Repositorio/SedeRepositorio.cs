using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class SedeRepositorio : RepositorioGenerico<Sede>, ISedeRepositorio
    {
        private readonly Context _context;

        public SedeRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Sede?> SelectByNombre(string nombre)
        {
            return await _context.Sedes
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Nombre == nombre && x.Activo);
        }

        public async Task<List<Sede>> SelectByResponsable(string responsable)
        {
            return await _context.Sedes
                .AsNoTracking()
                .Where(x => x.Responsable == responsable && x.Activo)
                .ToListAsync();
        }
    }
}
