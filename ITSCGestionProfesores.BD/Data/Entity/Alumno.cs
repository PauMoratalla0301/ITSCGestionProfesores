using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITSCGestionProfesores.BD.Data.Entity
{
    public class Alumno : EntityBase
    {
        public object Usuario;

        [Required(ErrorMessage = "El ID de usuario es obligatorio")]
        public int UsuarioId { get; set; }


        [Required(ErrorMessage = "El campo sexo es obligatorio")]
        [MaxLength(10, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Sexo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "La edad es obligatoria")]
        [Range(15, 100, ErrorMessage = "La edad debe estar entre {1} y {2} años")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El CUIL es obligatorio")]
        [MaxLength(30, ErrorMessage = "Máximo número de caracteres {1}")]
        public string CUIL { get; set; } = string.Empty;

        [Required(ErrorMessage = "La nacionalidad es obligatoria")]
        [MaxLength(30, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Pais { get; set; } = string.Empty;

        [Required(ErrorMessage = "La provincia es obligatoria")]
        [MaxLength(40, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Provincia { get; set; } = string.Empty;

        [Required(ErrorMessage = "El departamento es obligatorio")]
        [MaxLength(40, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Departamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El título base es obligatorio")]
        [MaxLength(60, ErrorMessage = "Máximo número de caracteres {1}")]
        public string TituloBase { get; set; } = string.Empty;
        public string Apellido { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaModificacion { get; set; }
        // Relaciones
        public List<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
        public List<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
        public List<Nota> Notas { get; set; } = new List<Nota>();
    }
}