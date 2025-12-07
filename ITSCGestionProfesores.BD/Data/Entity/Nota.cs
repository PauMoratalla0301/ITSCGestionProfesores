using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Nota : EntityBase
    {
        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0, 10, ErrorMessage = "La nota debe estar entre {1} y {2}")]
        public decimal Valor { get; set; }

        [MaxLength(500, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "La fecha de registro es obligatoria")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [ForeignKey(nameof(AlumnoId))]
        public Alumno? Alumno { get; set; }

        [Required(ErrorMessage = "La evaluación es obligatoria")]
        public int EvaluacionId { get; set; }

        [ForeignKey(nameof(EvaluacionId))]
        public Evaluacion? Evaluacion { get; set; }

        // Para diferenciar entre nota de TP y otras
        public bool EsTrabajoPractico { get; set; } = false;
    }
}