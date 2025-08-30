namespace PRINCIPIOS_SOLID.Interfaces
{
    // ISP: La interfaz solo define métodos necesarios para la gestión de calificaciones.
    public interface IAlmacenamientoCalificacion
    {
        void Guardar(Clases.Calificacion calificacion);
        Clases.Calificacion ObtenerPorId(int id);
    }
}