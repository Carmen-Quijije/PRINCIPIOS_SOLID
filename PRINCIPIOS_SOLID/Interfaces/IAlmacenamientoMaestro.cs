namespace PRINCIPIOS_SOLID.Interfaces
{
    // ISP: La interfaz solo define métodos necesarios para la gestión de maestros.
    public interface IAlmacenamientoMaestro
    {
        void Guardar(Clases.Maestro maestro);
        Clases.Maestro ObtenerPorId(int id);
    }
}