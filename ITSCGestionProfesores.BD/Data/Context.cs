using ITSCGestionProfesores.BD.Data.Entity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ITSCGestionProfesores.BD.Data
{
    public class Context : DbContext
    {
        // Entidades principales
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Asignatura> Asignaturas { get; set; }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Clase> Clases { get; set; }
        public DbSet<LibroTema> LibroTemas { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<TipoEvaluacion> TiposEvaluacion { get; set; }
        public DbSet<Evaluacion> Evaluaciones { get; set; }
        public DbSet<Nota> Notas { get; set; }
        public DbSet<Sede> Sedes { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
        public DbSet<EvaluacionFinal> EvaluacionesFinales { get; set; }

        public Context(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Evitar borrado en cascada para todas las relaciones
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // CONFIGURACIONES ESPECÍFICAS POR ENTIDAD

            // Nota - Configurar precisión decimal
            modelBuilder.Entity<Nota>(entity =>
            {
                entity.Property(n => n.Valor)
                      .HasPrecision(4, 2)  // Máximo 99.99
                      .IsRequired();

                entity.HasIndex(n => new { n.AlumnoId, n.EvaluacionId })
                      .IsUnique()
                      .HasDatabaseName("IX_Nota_AlumnoEvaluacion");
            });

            // TipoEvaluacion - Configurar precisión decimal
            modelBuilder.Entity<TipoEvaluacion>(entity =>
            {
                entity.Property(t => t.Peso)
                      .HasPrecision(5, 2)  // Máximo 999.99
                      .IsRequired();

                entity.HasIndex(t => t.Nombre)
                      .IsUnique()
                      .HasDatabaseName("IX_TipoEvaluacion_Nombre");
            });

            // Inscripcion - Clave única compuesta
            modelBuilder.Entity<Inscripcion>(entity =>
            {
                entity.HasIndex(i => new { i.AlumnoId, i.AsignaturaId })
                      .IsUnique()
                      .HasDatabaseName("IX_Inscripcion_AlumnoAsignatura");
            });

            // LibroTema - Relación uno a uno con Clase
            modelBuilder.Entity<LibroTema>(entity =>
            {
                entity.HasIndex(l => l.ClaseId)
                      .IsUnique()
                      .HasDatabaseName("IX_LibroTema_ClaseId");
            });

            // Asistencia - Control de duplicados
            modelBuilder.Entity<Asistencia>(entity =>
            {
                entity.HasIndex(a => new { a.AlumnoId, a.ClaseId })
                      .IsUnique()
                      .HasDatabaseName("IX_Asistencia_AlumnoClase");
            });

            // Evaluacion - Folio único
            modelBuilder.Entity<Evaluacion>(entity =>
            {
                entity.HasIndex(e => e.Folio)
                      .IsUnique()
                      .HasDatabaseName("IX_Evaluacion_Folio")
                      .HasFilter("[Folio] IS NOT NULL");
            });

            // EvaluacionFinal - Relación uno a uno
            modelBuilder.Entity<EvaluacionFinal>(entity =>
            {
                entity.HasIndex(e => e.EvaluacionId)
                      .IsUnique()
                      .HasDatabaseName("IX_EvaluacionFinal_EvaluacionId");
            });

            // Asignatura - Código único
            modelBuilder.Entity<Asignatura>(entity =>
            {
                entity.HasIndex(a => a.Codigo)
                      .IsUnique()
                      .HasDatabaseName("IX_Asignatura_Codigo");
            });

            // Profesor - Legajo único
            modelBuilder.Entity<Profesor>(entity =>
            {
                entity.HasIndex(p => p.Legajo)
                      .IsUnique()
                      .HasDatabaseName("IX_Profesor_Legajo");
            });

            // Alumno - CUIL único
            modelBuilder.Entity<Alumno>(entity =>
            {
                entity.HasIndex(a => a.CUIL)
                      .IsUnique()
                      .HasDatabaseName("IX_Alumno_CUIL");
            });

            // Sede - Nombre único
            modelBuilder.Entity<Sede>(entity =>
            {
                entity.HasIndex(s => s.Nombre)
                      .IsUnique()
                      .HasDatabaseName("IX_Sede_Nombre");
            });

            // Clase - Índice compuesto para búsquedas
            modelBuilder.Entity<Clase>(entity =>
            {
                entity.HasIndex(c => new { c.AsignaturaId, c.Fecha })
                      .HasDatabaseName("IX_Clase_AsignaturaFecha");
            });

            base.OnModelCreating(modelBuilder);
        }

        // Métodos opcionales para auditoría o lógica común
        public override int SaveChanges()
        {
            SetAuditFields();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SetAuditFields()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is EntityBase &&
                       (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                var entity = (EntityBase)entityEntry.Entity;

                if (entityEntry.State == EntityState.Added)
                {
                    
                }

                
            }
        }
    }
}