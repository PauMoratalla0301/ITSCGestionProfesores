using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Clase : EntityBase
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La hora de inicio es obligatoria")]
        public TimeSpan HoraInicio { get; set; }

        [Required(ErrorMessage = "La hora de fin es obligatoria")]
        public TimeSpan HoraFin { get; set; }

        [MaxLength(200, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El aula es obligatoria")]
        [MaxLength(20, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Aula { get; set; } = string.Empty;

        [Required(ErrorMessage = "La asignatura es obligatoria")]
        public int AsignaturaId { get; set; }

        [ForeignKey(nameof(AsignaturaId))]
        public Asignatura? Asignatura { get; set; }

        [Required(ErrorMessage = "El profesor es obligatorio")]
        public int ProfesorId { get; set; }

        [ForeignKey(nameof(ProfesorId))]
        public Profesor? Profesor { get; set; }

        // Para el folio del libro de temas
        public int? Folio { get; set; }
        public int? NumeroClase { get; set; }

        // Relaciones
        public List<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
        public LibroTema? LibroTema { get; set; }
    }
}