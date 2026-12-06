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

static void ListarTareas(List<Tarea> tareas)
{
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
        return;
    }
    var ordenadas = tareas
        .Select((t, i) => (Tarea: t, Numero: i + 1))
        .OrderBy(x => x.Tarea.Prioridad);
    foreach (var x in ordenadas)
    {
        var estado = x.Tarea.Hecha ? "[x]" : "[ ]";
        Console.WriteLine($"{x.Numero}. {estado} (P{x.Tarea.Prioridad}) {x.Tarea.Nombre}");
    }
}

class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}
