using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class AsistenciaDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public int AlumnoId { get; set; }
        public string AlumnoNombre { get; set; } = string.Empty;
        public int ClaseId { get; set; }
        public string ClaseDescripcion { get; set; } = string.Empty;
    }

    public class AsistenciaCreateDTO
    {
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        public string Estado { get; set; } = "Presente";

        [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El alumno es obligatorio")]
        public int AlumnoId { get; set; }

        [Required(ErrorMessage = "La clase es obligatoria")]
        public int ClaseId { get; set; }
    }

    public class AsistenciaUpdateDTO
    {
        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        public string Estado { get; set; } = "Presente";

        [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
        public string? Observaciones { get; set; }
    }
}
