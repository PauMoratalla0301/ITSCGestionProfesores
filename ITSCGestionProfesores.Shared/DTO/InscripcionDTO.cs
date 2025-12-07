using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class InscripcionDTO : CrearInscripcionDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public string? AlumnoNombre { get; set; }
        public string? AlumnoApellido { get; set; }
        public string? AsignaturaNombre { get; set; }
        public string? ProfesorNombre { get; set; }
    }
}
