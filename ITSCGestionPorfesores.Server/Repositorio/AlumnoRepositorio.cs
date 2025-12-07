using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
    public class AlumnoRepositorio : RepositorioGenerico<Alumno>, IAlumnoRepositorio
    {
        private readonly Context _context;

        public AlumnoRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Alumno?> SelectByUsuarioId(int usuarioId)
        {
            return await _context.Alumnos
                .Include(a => a.Usuario)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.Activo);
        }

        public async Task<Alumno?> SelectByCUIL(string cuil)
        {
            return await _context.Alumnos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CUIL == cuil && x.Activo);
        }

        public async Task<List<Alumno>> SelectByProvincia(string provincia)
        {
            return await _context.Alumnos
                .AsNoTracking()
                .Where(x => x.Provincia == provincia && x.Activo)
                .ToListAsync();
        }
    }
}
