using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class CrearNotaDTO
    {
        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0, 10, ErrorMessage = "La nota debe estar entre {1} y {2}")]
        public decimal Valor { get; set; }

        [MaxLength(500, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "La evaluación es obligatoria")]
        public int EvaluacionId { get; set; }

        public bool EsTrabajoPractico { get; set; } = false;
    }

    

    
}