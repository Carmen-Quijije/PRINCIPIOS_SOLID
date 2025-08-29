using System.Collections.Generic;
using PRINCIPIOS_SOLID.Clases;

namespace PRINCIPIOS_SOLID.Interfaces
{
    // OCP: Se puede crear nuevas implementaciones (por ejemplo, almacenamiento en base de datos) sin modificar esta clase.
    // LSP: Esta clase puede sustituir a cualquier otra implementación de IAlmacenamientoEstudiante sin afectar la lógica de negocio.
    public class AlmacenamientoEstudianteMemoria : IAlmacenamientoEstudiante
    {
        private readonly Dictionary<int, Estudiante> _estudiantes = new();

        public void Guardar(Estudiante estudiante)
        {
            _estudiantes[estudiante.Id] = estudiante;
        }

        public Estudiante ObtenerPorId(int id)
        {
            _estudiantes.TryGetValue(id, out var estudiante);
            return estudiante;
        }
    }
}