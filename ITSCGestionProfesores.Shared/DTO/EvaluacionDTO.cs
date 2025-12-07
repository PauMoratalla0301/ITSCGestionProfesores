using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class EvaluacionDTO : CrearEvaluacionDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public string? TipoEvaluacionNombre { get; set; }
        public string? AsignaturaNombre { get; set; }
        public string? SedeNombre { get; set; }
    }
}
