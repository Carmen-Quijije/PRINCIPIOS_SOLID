namespace PRINCIPIOS_SOLID.Interfaces
{
    // ISP: La interfaz solo define métodos necesarios para la gestión de cursos.
    public interface IAlmacenamientoCurso
    {
        void Guardar(Clases.Curso curso);
        Clases.Curso ObtenerPorId(int id);
    }
}