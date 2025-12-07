using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class CrearAsignaturaDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El código es obligatorio")]
        [MaxLength(20, ErrorMessage = "Máximo número de caracteres {1}")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La carga horaria es obligatoria")]
        [Range(1, 200, ErrorMessage = "La carga horaria debe estar entre {1} y {2} horas")]
        public int CargaHoraria { get; set; }

        [MaxLength(500, ErrorMessage = "Máximo número de caracteres {1}")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El profesor es obligatorio")]
        public int ProfesorId { get; set; }
    }

    

   
}