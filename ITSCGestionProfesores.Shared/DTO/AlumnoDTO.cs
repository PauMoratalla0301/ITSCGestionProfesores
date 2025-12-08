using System.ComponentModel.DataAnnotations;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class AlumnoDTO
    {
        public int Id { get; set; }
        public string CUIL { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public int Edad { get; set; }
        public string Pais { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string TituloBase { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }

    public class AlumnoCreateDTO
    {
        [Required(ErrorMessage = "El CUIL es obligatorio")]
        [StringLength(30, ErrorMessage = "Máximo 30 caracteres")]
        public string CUIL { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El sexo es obligatorio")]
        [StringLength(10, ErrorMessage = "Máximo 10 caracteres")]
        public string Sexo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime FechaNacimiento { get; set; }

        [Range(15, 100, ErrorMessage = "La edad debe estar entre 15 y 100 años")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "La nacionalidad es obligatoria")]
        [StringLength(30, ErrorMessage = "Máximo 30 caracteres")]
        public string Pais { get; set; } = string.Empty;

        [Required(ErrorMessage = "La provincia es obligatoria")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        public string Provincia { get; set; } = string.Empty;

        [Required(ErrorMessage = "El departamento es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        public string Departamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El título base es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        public string TituloBase { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }

    public class AlumnoUpdateDTO : AlumnoCreateDTO
    {
        public int Id { get; set; }
    }
}
