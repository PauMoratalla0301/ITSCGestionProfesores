using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{

    public class AlumnoDTO : CrearAlumnoDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public string? UsuarioNombre { get; set; }
        public string? UsuarioApellido { get; set; }
        public string? UsuarioEmail { get; set; }
    }
}
