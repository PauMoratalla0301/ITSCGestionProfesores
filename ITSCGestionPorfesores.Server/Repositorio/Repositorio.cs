using ITSCGestionProfesores.BD.Data;
using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace ITSCGestionProfesores.Server.Repositorio
{
   

    public class RepositorioGenerico<E> : IRepositorioGenerico<E> where E : class, IEntityBase
    {
        private readonly Context _context;

        public RepositorioGenerico(Context context)
        {
            _context = context;
        }

        public async Task<bool> Existe(int id)
        {
            try
            {
                return await _context.Set<E>()
                    .AnyAsync(x => x.Id == id && x.Activo);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<E>> Select()
        {
            try
            {
                return await _context.Set<E>()
                    .Where(x => x.Activo)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener registros: {ex.Message}", ex);
            }
        }

        public async Task<E?> SelectById(int id)
        {
            try
            {
                return await _context.Set<E>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id && x.Activo);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener registro con ID {id}: {ex.Message}", ex);
            }
        }

        public async Task<int> Insert(E entidad)
        {
            try
            {
                // Asegurar que la entidad esté activa
                entidad.Activo = true;

                await _context.Set<E>().AddAsync(entidad);
                await _context.SaveChangesAsync();
                return entidad.Id;
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"Error de base de datos al insertar: {dbEx.InnerException?.Message}", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al insertar registro: {ex.Message}", ex);
            }
        }

        public async Task<bool> Update(int id, E entidad)
        {
            if (id != entidad.Id)
            {
                return false;
            }

            var existe = await Existe(id);
            if (!existe)
            {
                return false;
            }

            try
            {
                // Mantener el estado Activo
                entidad.Activo = true;

                _context.Set<E>().Update(entidad);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"Error de base de datos al actualizar: {dbEx.InnerException?.Message}", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar registro: {ex.Message}", ex);
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var entidad = await _context.Set<E>()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entidad == null)
                {
                    return false;
                }

                // Soft delete
                entidad.Activo = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception($"Error de base de datos al eliminar: {dbEx.InnerException?.Message}", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar registro: {ex.Message}", ex);
            }
        }
    }
}