namespace ejercicioS2;

public class Curso
{
    public int Id {get; set;} //PK
    public string Nombre {get; set;}
    public int unidadesValorativas {get; set;}
    
    public int ProfesorId {get; set;} //FK - Llave foranea
    public Profesor Profesor {get; set;} //Navigation property
}