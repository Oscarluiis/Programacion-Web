// See https://aka.ms/new-console-template for more information

using ejercicioS2;

class Program
{
    static void Main(string[] args)
    {
        var context = new UniversidadContext();
        
        var estudiante = new Estudiante
        {
            Nombre = "Juan Perez",
            Email = "juan@test.com",
            Activo = true
        };
        
        context.agregar(estudiante);
        Console.WriteLine($"Estudiante: {estudiante.Nombre} " +
                          $"(ID: {estudiante.Id}) " +
                          $"(Email: {estudiante.Email}) " +
                          $"(Activo: {estudiante.Activo})");
        
        Console.WriteLine($"Total de estudiantes registrados: {context.Estudiantes.Count}");
        
        var estudiante2 = new Estudiante
        {
            Nombre = "Carlos Valderrama",
            Email = "carlos@test.com",
            Activo = false
        };
        
        context.agregar(estudiante2);
        Console.WriteLine($"Estudiante: {estudiante2.Nombre} " +
                          $"(ID: {estudiante2.Id}) " +
                          $"(Email: {estudiante2.Email}) " +
                          $"(Activo: {estudiante2.Activo})");
        
        Console.WriteLine($"Total de estudiantes registrados: {context.Estudiantes.Count}");
        
    }
}