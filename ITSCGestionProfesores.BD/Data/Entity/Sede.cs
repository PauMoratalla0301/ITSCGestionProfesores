using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Sede : EntityBase
    {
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

        // Relaciones
        public List<Evaluacion> Evaluaciones { get; set; } = new List<Evaluacion>();
    }
}