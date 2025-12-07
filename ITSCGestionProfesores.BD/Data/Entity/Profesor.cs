using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Profesor : EntityBase
    {
        [Required(ErrorMessage = "El ID de usuario es obligatorio")]
        public int UsuarioId { get; set; }

       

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

        // Relaciones
        public List<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();
        public List<Clase> Clases { get; set; } = new List<Clase>();
    }
}