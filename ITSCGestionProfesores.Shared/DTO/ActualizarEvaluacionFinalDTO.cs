using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ActualizarEvaluacionFinalDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "La evaluación es obligatoria")]
        public int EvaluacionId { get; set; }

        [Required(ErrorMessage = "El presidente de mesa es obligatorio")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string PresidenteMesa { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? VocalMesa { get; set; }

        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? SecretarioMesa { get; set; }

        [MaxLength(200, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? ObservacionesMesa { get; set; }

        public DateTime? FechaActa { get; set; }

        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? NumeroActa { get; set; }
    }
}
