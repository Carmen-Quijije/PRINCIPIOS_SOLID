namespace PRINCIPIOS_SOLID.Interfaces
{
    // ISP: La interfaz solo define métodos necesarios para la gestión de matrículas.
    public interface IAlmacenamientoMatricula
    {
        void Guardar(Clases.Matricula matricula);
        Clases.Matricula ObtenerPorId(int id);
    }
}