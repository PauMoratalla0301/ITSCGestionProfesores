using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class LibroTemaDTO : CrearLibroTemaDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public string? AsignaturaNombre { get; set; }
        public DateTime? ClaseFecha { get; set; }
    }
}
