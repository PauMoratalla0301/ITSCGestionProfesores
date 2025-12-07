using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ActualizarAlumnoDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo es obligatorio")]
        [MaxLength(10, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Sexo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo fecha es obligatorio")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El campo edad es obligatorio")]
        [Range(15, 100, ErrorMessage = "La edad debe estar entre {1} y {2} años")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El CUIL es obligatorio")]
        [MaxLength(30, ErrorMessage = "Máximo número de caracteres {1}")]
        public string CUIL { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo nacionalidad es obligatorio")]
        [MaxLength(30, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Pais { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo provincia es obligatorio")]
        [MaxLength(40, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Provincia { get; set; } = string.Empty;

        [Required(ErrorMessage = "El departamento es obligatorio")]
        [MaxLength(40, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Departamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo título es obligatorio")]
        [MaxLength(60, ErrorMessage = "Máximo número de caracteres {1}")]
        public string TituloBase { get; set; } = string.Empty;
    }
}
