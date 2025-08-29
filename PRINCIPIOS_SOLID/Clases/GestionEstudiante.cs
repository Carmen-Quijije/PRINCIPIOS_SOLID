using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRINCIPIOS_SOLID.Interfaces;

namespace PRINCIPIOS_SOLID.Clases
{
    public class GestionEstudiante
    {
        private readonly IAlmacenamientoEstudiante _almacenamiento;

        public GestionEstudiante(IAlmacenamientoEstudiante almacenamiento)
        {
            _almacenamiento = almacenamiento;   
        }

        public void RegistrarEstudiante(Estudiante estudiante)
        {
            _almacenamiento.Guardar(estudiante);
        }

        public Estudiante ConsultarEstudiante(int id)
        {
            return _almacenamiento.ObtenerPorId(id);
        }
    }
}
