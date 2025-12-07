using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Evaluacion : EntityBase
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [MaxLength(500, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El tipo de evaluación es obligatorio")]
        public int TipoEvaluacionId { get; set; }

        [ForeignKey(nameof(TipoEvaluacionId))]
        public TipoEvaluacion? TipoEvaluacion { get; set; }

        [Required(ErrorMessage = "La asignatura es obligatoria")]
        public int AsignaturaId { get; set; }

        [ForeignKey(nameof(AsignaturaId))]
        public Asignatura? Asignatura { get; set; }

        // Folio para examen final
        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Folio { get; set; }

        // Campos específicos para examen final
        public int? SedeId { get; set; }

        [ForeignKey(nameof(SedeId))]
        public Sede? Sede { get; set; }

        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }

        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Aula { get; set; }

        // Relaciones
        public List<Nota> Notas { get; set; } = new List<Nota>();
        public EvaluacionFinal? EvaluacionFinal { get; set; }
    }
}