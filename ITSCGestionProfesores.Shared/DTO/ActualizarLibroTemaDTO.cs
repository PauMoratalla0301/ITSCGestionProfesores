using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ActualizarLibroTemaDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Los temas abordados son obligatorios")]
        [MaxLength(2000, ErrorMessage = "Máximo número de caracteres {1}")]
        public string TemasAbordados { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? ActividadesRealizadas { get; set; }

        [MaxLength(500, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? MaterialUtilizado { get; set; }

        [MaxLength(500, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? TareaAsignada { get; set; }

        [Required(ErrorMessage = "La clase es obligatoria")]
        public int ClaseId { get; set; }
    }
}
