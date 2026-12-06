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
            AgregarTarea(tareas);
            break;
        case "2":
            ListarTareas(tareas);
            break;
        case "3":
            MarcarHecha(tareas);
            break;
        case "4":
            EliminarTarea(tareas);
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
    Console.Write("Prioridad (1 a 3): ");
    if (!int.TryParse(Console.ReadLine(), out var prioridad) || prioridad < 1 || prioridad > 3)
    {
        Console.WriteLine("Prioridad no valida. Debe ser un numero de 1 a 3.");
        return;
    }
    tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad });
    Console.WriteLine("Tarea agregada.");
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

static void MarcarHecha(List<Tarea> tareas)
{
    Console.Write("Numero de la tarea: ");
    if (!int.TryParse(Console.ReadLine(), out var numero) || numero < 1 || numero > tareas.Count)
    {
        Console.WriteLine("Numero de tarea no valido.");
        return;
    }
    tareas[numero - 1].Hecha = true;
    Console.WriteLine($"Tarea '{tareas[numero - 1].Nombre}' marcada como hecha.");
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