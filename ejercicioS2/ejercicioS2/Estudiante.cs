using System.ComponentModel.DataAnnotations;

namespace ejercicioS2;

public class Estudiante
{
    public int Id {get; set;}

    [Required]
    [MaxLength(100)]
    public string Nombre {get; set;}
    
    [Required]
    [EmailAddress] //@
    public string Email {get; set;}
    
    public bool Activo {get; set;}
}