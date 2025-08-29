// OCP: Se puede extender la funcionalidad de Maestro mediante herencia sin modificar la clase base.
namespace PRINCIPIOS_SOLID.Clases
{
    public class Maestro
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Especialidad { get; set; }
        public int AñosExperiencia { get; set; }
    }

    // Ejemplo de extensión sin modificar la clase base
    public class MaestroInvestigador : Maestro
    {
        public string LineaInvestigacion { get; set; }
    }
}