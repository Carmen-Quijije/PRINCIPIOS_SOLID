namespace PRINCIPIOS_SOLID.Interfaces
{
    public interface IAlmacenamientoEstudiante
    {
        void Guardar(Clases.Estudiante estudiante);
        Clases.Estudiante ObtenerPorId(int id);
    }
}