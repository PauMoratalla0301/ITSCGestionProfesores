using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class NotaDTO
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int AlumnoId { get; set; }
        public string AlumnoNombre { get; set; } = string.Empty;
        public int EvaluacionId { get; set; }
        public string EvaluacionNombre { get; set; } = string.Empty;
        public bool EsTrabajoPractico { get; set; }
    }

    public class NotaCreateDTO
    {
        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0, 10, ErrorMessage = "La nota debe estar entre 0 y 10")]
        public decimal Valor { get; set; }

        [StringLength(500, ErrorMessage = "Máximo 500 caracteres")]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "La evaluación es obligatoria")]
        public int EvaluacionId { get; set; }

        public bool EsTrabajoPractico { get; set; }
    }

    public class NotaUpdateDTO
    {
        [Required(ErrorMessage = "El valor es obligatorio")]
        [Range(0, 10, ErrorMessage = "La nota debe estar entre 0 y 10")]
        public decimal Valor { get; set; }

        [StringLength(500, ErrorMessage = "Máximo 500 caracteres")]
        public string? Observaciones { get; set; }
        public bool EsTrabajoPractico { get; set; }
    }

    public class NotaAlumnoDTO
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public string? Observaciones { get; set; }
        public int AlumnoId { get; set; }
        public int EvaluacionId { get; set; }
        public string EvaluacionNombre { get; set; } = string.Empty;
    }
}
