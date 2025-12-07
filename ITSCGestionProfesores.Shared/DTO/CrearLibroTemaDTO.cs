using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class CrearLibroTemaDTO
    {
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