using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ActualizarProfesorDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "La especialidad es obligatoria")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El legajo es obligatorio")]
        [MaxLength(20, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Legajo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria")]
        public DateTime FechaIngreso { get; set; }

        [MaxLength(15, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? EmailInstitucional { get; set; }
    }
}
