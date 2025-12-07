using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class NotaDTO : CrearNotaDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string? AlumnoNombreCompleto { get; set; }
        public string? AlumnoApellido { get; set; }
        public string? AlumnoNombre { get; set; }
        public string? AlumnoSexo { get; set; }
        public string? AlumnoDocumento { get; set; }
        public string? EvaluacionNombre { get; set; }
        public string? AsignaturaNombre { get; set; }
    }
}
