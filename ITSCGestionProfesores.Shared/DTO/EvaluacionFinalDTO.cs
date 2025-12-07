using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class EvaluacionFinalDTO : CrearEvaluacionFinalDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public string? EvaluacionNombre { get; set; }
        public string? AsignaturaNombre { get; set; }
        public DateTime? EvaluacionFecha { get; set; }
        public string? SedeNombre { get; set; }
        public string? Folio { get; set; }
    }
}

