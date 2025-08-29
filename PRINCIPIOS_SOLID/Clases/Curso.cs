// LSP: Esta clase puede ser sustituida por una subclase sin afectar la funcionalidad.
namespace PRINCIPIOS_SOLID.Clases
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Creditos { get; set; }
        public string Area { get; set; }
        public string Codigo { get; set; }
    }

    // Subclase que puede sustituir a Curso sin romper el sistema
    public class CursoVirtual : Curso
    {
        public string Plataforma { get; set; }
    }
}