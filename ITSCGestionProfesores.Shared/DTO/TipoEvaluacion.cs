using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class TipoEvaluacionDTO : CrearTipoEvaluacionDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
    }
}
