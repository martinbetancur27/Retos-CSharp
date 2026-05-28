public class Buscador()
{
    public static void Main()
    {
        List<string> inventario = new List<string> { "Manzana", "Banana", "Naranja", "Pera", "Uva" };
        Console.WriteLine("Ingrese el nombre de la fruta que desea buscar:");
        string search = Console.ReadLine();

        if (inventario.Exists(p => p == search))
            Console.WriteLine($"Fruta encontrada: {search}");
        else
            Console.WriteLine($"Fruta no encontrada: {search}");
    }
}