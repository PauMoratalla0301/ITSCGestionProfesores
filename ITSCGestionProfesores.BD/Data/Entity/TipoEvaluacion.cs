using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class TipoEvaluacion : EntityBase
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Nombre { get; set; } = string.Empty; // "Parcial", "TP", "Final", "Recuperatorio", etc.

        [MaxLength(200, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El peso es obligatorio")]
        [Range(0, 100, ErrorMessage = "El peso debe estar entre {1} y {2}")]
        public decimal Peso { get; set; } // Porcentaje que aporta a la nota final

        // Relaciones
        public List<Evaluacion> Evaluaciones { get; set; } = new List<Evaluacion>();
    }
}