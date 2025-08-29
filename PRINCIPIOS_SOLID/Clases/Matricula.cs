// ISP: Si se requiere una interfaz, debe ser específica y no obligar a implementar métodos innecesarios.
namespace PRINCIPIOS_SOLID.Clases
{
    public class Matricula
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public int CursoId { get; set; }
        public DateTime FechaMatricula { get; set; }
        public string Estado { get; set; }
    }
}

namespace PRINCIPIOS_SOLID.Interfaces
{
    // ISP: La interfaz solo define métodos necesarios para la gestión de matrícula.
    public interface IMatriculaRepository
    {
        void Guardar(PRINCIPIOS_SOLID.Clases.Matricula matricula);
        PRINCIPIOS_SOLID.Clases.Matricula ObtenerPorId(int id);
    }
}