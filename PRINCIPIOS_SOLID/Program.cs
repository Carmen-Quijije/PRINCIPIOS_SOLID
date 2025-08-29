using PRINCIPIOS_SOLID.Clases;

// SRP: Estudiante solo representa datos de estudiante.
// OCP: Maestro puede ser extendido sin modificar la clase base.
// LSP: Curso puede ser sustituido por una subclase sin romper el sistema.
// ISP: Matricula puede gestionarse mediante una interfaz específica.
// DIP: Calificacion puede gestionarse mediante una abstracción.

public class Program
{
    public static void Main()
    {
        // Estudiante (SRP)
        var estudiante = new Estudiante
        {
            Id = 1,
            Nombre = "Carmen Beatriz Quijije Cumbicos",
            Correo = "carmenquijijec@gmail.com",
            FechaNacimiento = new DateTime(1990, 7, 31),
            Carrera = "Desarrollo de Software"
        };
        Console.WriteLine($"[SRP] Estudiante: {estudiante.Nombre}, Correo: {estudiante.Correo}, Nacimiento: {estudiante.FechaNacimiento.ToShortDateString()}, Carrera: {estudiante.Carrera}");

        // Maestro (OCP)
        var maestro = new Maestro
        {
            Id = 1,
            Nombre = "Eduardo Manosalvas",
            Correo = "eduardomanosalvas@gmail.com",
            Especialidad = "Ingeniero en Sistemas",
            AñosExperiencia = 10
        };
        Console.WriteLine($"[OCP] Maestro: {maestro.Nombre}, Correo: {maestro.Correo}, Especialidad: {maestro.Especialidad}, Experiencia: {maestro.AñosExperiencia} años");

        // Curso (LSP)
        var curso = new Curso
        {
            Id = 1,
            Nombre = "Desarrollo de Software",
            Creditos = 35,
            Area = "Técnica",
            Codigo = "DES101"
        };
        Console.WriteLine($"[LSP] Curso:{curso.Id}, Carrera: {curso.Nombre}, Créditos: {curso.Creditos}, Área: {curso.Area}, Código: {curso.Codigo}");

        // Matricula (ISP)
        var matricula = new Matricula
        {

            EstudianteId = estudiante.Id,
            CursoId = curso.Id,
            FechaMatricula = DateTime.Now,
            Estado = "Activa"
        };
        Console.WriteLine($"[ISP] Matrícula: {matricula.Estado}, Estudiante:{estudiante.Nombre}, Curso:{curso.Id}, Carrera: {curso.Nombre}, Fecha: {DateTime.Now.ToShortDateString()}");

        // Calificacion (DIP)
        var calificacion = new Calificacion
        {
            EstudianteId = estudiante.Id,
            CursoId = curso.Id,
            Nota = 8.5,
            Fecha = DateTime.Now
        };
        // Lógica para mostrar el estado de la nota
        string estado;
        if (calificacion.Nota >= 7)
            estado = "Aprobado";
        else if (calificacion.Nota >= 5)
            estado = "Supletorio";
        else
            estado = "Reprobado";

        Console.WriteLine($"[DIP] Calificación Estudiante ={estudiante.Nombre}, Profesor={maestro.Nombre}, Materia={curso.Nombre}, Nota: {calificacion.Nota}, Estado: {estado}, Fecha: {calificacion.Fecha.ToShortDateString()}");
    }
}
