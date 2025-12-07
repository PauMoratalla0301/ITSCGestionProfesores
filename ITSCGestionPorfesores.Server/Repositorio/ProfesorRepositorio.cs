using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class ProfesorRepositorio : RepositorioGenerico<Profesor>, IProfesorRepositorio
    {
        private readonly Context _context;

        public ProfesorRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Profesor?> SelectByUsuarioId(int usuarioId)
        {
            return await _context.Profesores
                .Include(p => p.UsuarioId)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.Activo);
        }

        public async Task<Profesor?> SelectByLegajo(string legajo)
        {
            return await _context.Profesores
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Legajo == legajo && x.Activo);
        }

        public async Task<List<Profesor>> SelectByEspecialidad(string especialidad)
        {
            return await _context.Profesores
                .AsNoTracking()
                .Where(x => x.Especialidad == especialidad && x.Activo)
                .ToListAsync();
        }
    }
}