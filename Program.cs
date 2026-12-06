var tareas = new List<Tarea>();
var salir = false;

while (!salir)
{
    Console.WriteLine();
    Console.WriteLine("=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Elija una opcion: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine("Opcion pendiente de implementar.");
            break;
        case "2":
            Console.WriteLine("Opcion pendiente de implementar.");
            break;
        case "3":
            Console.WriteLine("Opcion pendiente de implementar.");
            break;
        case "4":
            Console.WriteLine("Opcion pendiente de implementar.");
            break;
        case "5":
            salir = true;
            Console.WriteLine("Hasta luego.");
            break;
        default:
            Console.WriteLine("Opcion no valida.");
            break;
    }
}

static void AgregarTarea(List<Tarea> tareas)
{
    Console.Write("Nombre de la tarea: ");
    var nombre = (Console.ReadLine() ?? "").Trim();
    if (nombre == "")
    {
        Console.WriteLine("El nombre no puede estar vacio.");
        return;
    }
    tareas.Add(new Tarea { Nombre = nombre, Prioridad = 1 });
}

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}
