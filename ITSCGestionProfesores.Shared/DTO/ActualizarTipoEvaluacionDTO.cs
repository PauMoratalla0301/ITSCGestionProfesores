using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ActualizarTipoEvaluacionDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El peso es obligatorio")]
        [Range(0, 100, ErrorMessage = "El peso debe estar entre {1} y {2}")]
        public decimal Peso { get; set; }
    }

}
