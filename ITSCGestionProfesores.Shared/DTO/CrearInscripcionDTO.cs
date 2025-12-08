using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class CrearInscripcionDTO
    {

        [Required(ErrorMessage = "La fecha de inscripción es obligatoria")]
        public DateTime FechaInscripcion { get; set; }

        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Estado { get; set; } = "Activo";

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "La asignatura es obligatoria")]
        public int AsignaturaId { get; set; }
    }
}