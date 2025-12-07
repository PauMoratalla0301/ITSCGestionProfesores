using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class CrearAsistenciaDTO
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El estado de asistencia es obligatorio")]
        [MaxLength(20, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Estado { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "La clase es obligatoria")]
        public int ClaseId { get; set; }
    }

   
}