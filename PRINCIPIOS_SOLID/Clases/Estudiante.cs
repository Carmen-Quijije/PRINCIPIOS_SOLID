using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRINCIPIOS_SOLID.Clases
{
    // SRP: Esta clase solo representa los datos de un estudiante.
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }  
        public DateTime FechaNacimiento { get; set; }
        public string Carrera { get; set; }
    }
}
