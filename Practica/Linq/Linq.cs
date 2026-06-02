public class Linq()
{
    public static void Main()
    {
        var lista = new List<int>();

        for (int i = 1; i <= 10; i++)
            lista.Add(i);

        Console.WriteLine("Números mayores a 4");
        var listaMayorCuatro = lista.Where(p => p > 4);

        foreach (var item in listaMayorCuatro)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("Buscando a Ana");
        var cliente = new List<string>() { "Juan", "Ana", "Luis" };

        Console.WriteLine(cliente.FirstOrDefault(p => p.Equals("Ana")) ?? "No esta Ana");
    }
}