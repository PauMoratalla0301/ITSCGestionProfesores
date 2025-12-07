using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ActualizarSedeDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [MaxLength(200, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Direccion { get; set; } = string.Empty;

        [MaxLength(15, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Email { get; set; }

        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Responsable { get; set; }
    }
}
