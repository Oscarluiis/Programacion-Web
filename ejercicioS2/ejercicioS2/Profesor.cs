namespace ejercicioS2;

public class Profesor
{
    public int Id {get; set;}
    public string Nombre {get; set;}
    public string Email {get; set;}
    public string Especializacion {get; set;}

    public List<Curso> Cursos { get; set; } = new List<Curso>(); //Navigation Property
}