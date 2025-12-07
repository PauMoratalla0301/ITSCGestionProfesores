using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class LibroTemaRepositorio : RepositorioGenerico<LibroTema>, ILibroTemaRepositorio
    {
        private readonly Context _context;

        public LibroTemaRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<LibroTema?> SelectByClaseId(int claseId)
        {
            return await _context.LibroTemas
                .Include(lt => lt.Clase)
                    .ThenInclude(c => c!.Asignatura)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ClaseId == claseId && x.Activo);
        }

        public async Task<List<LibroTema>> SelectByFechaRegistro(DateTime fecha)
        {
            return await _context.LibroTemas
                .Include(lt => lt.Clase)
                .AsNoTracking()
                .Where(x => x.FechaRegistro.HasValue &&
                           x.FechaRegistro.Value.Date == fecha.Date &&
                           x.Activo)
                .ToListAsync();
        }
    }
}
