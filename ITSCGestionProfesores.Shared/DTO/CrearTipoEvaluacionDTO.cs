using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class CrearTipoEvaluacionDTO
    {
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