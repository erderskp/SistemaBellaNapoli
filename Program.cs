public class SistemaBellaNapoli
{
    static void Main(string[] args)
    {
        Console.WriteLine("============ Pizzería Bella Napoli ============");
        Console.WriteLine("¡Bienvenido a Pizzería Bella Napoli!");
        Console.WriteLine("Todas nuestras pizzas incluyen: Tomate y Mozzarella\n");

        List<string> ingredientesBase = new List<string> { "Tomate", "Mozzarella" };

        Console.WriteLine("Menú:");
        Console.WriteLine("1. Pizza vegetariana");
        Console.WriteLine("2. Pizza no vegetariana");
        Console.Write("¿Qué desea ordenar? ");
        int opcion = Convert.ToInt32(Console.ReadLine());

        List<string> ingredientesExtra = new List<string>();
        string tipoPizza = "";

        if (opcion == 1)
        {
            tipoPizza = "Vegetariana";
            ingredientesExtra = new List<string> { "Pimiento", "Tofu" };
        }
        else if (opcion == 2)
        {
            tipoPizza = "No vegetariana";
            ingredientesExtra = new List<string> { "Pepperoni", "Jamón", "Salmón" };
        }
        else
        {
            Console.WriteLine("Opción inválida.");
            return;
        }

        Console.WriteLine($"\nUsted ha escogido una pizza {tipoPizza}.");
        Console.WriteLine("Ingredientes adicionales disponibles:");

        for (int i = 0; i < ingredientesExtra.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {ingredientesExtra[i]}");
        }

        Console.Write("¿Cuál ingrediente adicional desea añadir? ");
        int seleccion = Convert.ToInt32(Console.ReadLine());

        if (seleccion < 1 || seleccion > ingredientesExtra.Count)
        {
            Console.WriteLine("Ingrediente inválido.");
            return;
        }

        ingredientesBase.Add(ingredientesExtra[seleccion - 1]);

        Console.WriteLine("\nDetalles de la orden:");
        Console.WriteLine($"Tipo de pizza: {tipoPizza}");
        Console.WriteLine("Ingredientes: " + string.Join(", ", ingredientesBase));
        Console.WriteLine("¡Gracias por su orden!");
    }
    
}