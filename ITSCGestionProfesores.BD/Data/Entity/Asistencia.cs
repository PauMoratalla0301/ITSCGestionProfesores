using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Asistencia : EntityBase
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El estado de asistencia es obligatorio")]
        [MaxLength(20, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Estado { get; set; } = string.Empty; // "Presente", "Ausente", "Justificado", "Tardanza"

        [MaxLength(200, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [ForeignKey(nameof(AlumnoId))]
        public Alumno? Alumno { get; set; }

        [Required(ErrorMessage = "La clase es obligatoria")]
        public int ClaseId { get; set; }

        [ForeignKey(nameof(ClaseId))]
        public Clase? Clase { get; set; }
    }
}