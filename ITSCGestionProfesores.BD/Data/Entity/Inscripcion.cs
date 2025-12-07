using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Inscripcion : EntityBase
    {
        [Required(ErrorMessage = "La fecha de inscripción es obligatoria")]
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;

        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Estado { get; set; } = "Activo"; // "Activo", "Inactivo", "Aprobado", "Reprobado"

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [ForeignKey(nameof(AlumnoId))]
        public Alumno? Alumno { get; set; }

        [Required(ErrorMessage = "La asignatura es obligatoria")]
        public int AsignaturaId { get; set; }

        [ForeignKey(nameof(AsignaturaId))]
        public Asignatura? Asignatura { get; set; }
    }
}