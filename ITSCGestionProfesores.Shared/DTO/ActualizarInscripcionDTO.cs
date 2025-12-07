using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ActualizarInscripcionDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "La fecha de inscripción es obligatoria")]
        public DateTime FechaInscripcion { get; set; }

        [MaxLength(50, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Estado { get; set; }

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "La asignatura es obligatoria")]
        public int AsignaturaId { get; set; }
    }
}
