using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITSCGestionProfesores.Shared.DTO
{
    public class ProfesorDTO : CrearProfesorDTO
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
        public string Nombre { get; set; } // Agregado para corregir CS1061
    }
}
