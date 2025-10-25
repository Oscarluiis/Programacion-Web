namespace ejercicioS2;

public class UniversidadContext
{
    public List<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
    public List<Profesor> Profesores { get; set; } = new List<Profesor>();
    public List<Curso> Cursos { get; set; } = new List<Curso>();

    public void agregar(Estudiante estudiante)
    {
        estudiante.Id = Estudiantes.Count + 1;
        Estudiantes.Add(estudiante);
    }
}