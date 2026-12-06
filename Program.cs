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

static void EliminarTarea(List<Tarea> tareas)
{
    Console.Write("Numero de la tarea: ");
    if (!int.TryParse(Console.ReadLine(), out var numero) || numero < 1 || numero > tareas.Count)
    {
        Console.WriteLine("Numero de tarea no valido.");
        return;
    }
    var nombre = tareas[numero - 1].Nombre;
    tareas.RemoveAt(numero - 1);
    Console.WriteLine($"Tarea '{nombre}' eliminada.");
}

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}
