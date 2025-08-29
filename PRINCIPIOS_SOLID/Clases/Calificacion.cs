// DIP: La clase de gestión depende de una abstracción, no de una implementación concreta.
namespace PRINCIPIOS_SOLID.Clases
{
    public class Calificacion
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public int CursoId { get; set; }
        public double Nota { get; set; }
        public DateTime Fecha { get; set; }
    }
}

namespace PRINCIPIOS_SOLID.Interfaces
{
    public interface ICalificacionRepository
    {
        void Guardar(PRINCIPIOS_SOLID.Clases.Calificacion calificacion);
        PRINCIPIOS_SOLID.Clases.Calificacion ObtenerPorId(int id);
    }
}

namespace PRINCIPIOS_SOLID.Clases
{
    // DIP: GestionCalificacion depende de la abstracción ICalificacionRepository.
    public class GestionCalificacion
    {
        private readonly Interfaces.ICalificacionRepository _repository;

        public GestionCalificacion(Interfaces.ICalificacionRepository repository)
        {
            _repository = repository;
        }

        public void RegistrarCalificacion(Calificacion calificacion)
        {
            _repository.Guardar(calificacion);
        }

        public Calificacion ConsultarCalificacion(int id)
        {
            return _repository.ObtenerPorId(id);
        }
    }
}