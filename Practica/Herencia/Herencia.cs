public class Herencia()
{
    public static void Main()
    {
        var vehiculo = new Moto();
        Console.WriteLine("Seteando valor en 3");
        vehiculo.Velocidad = 3;
        Console.WriteLine($"Mostrando valor {vehiculo.Velocidad}");
    }
}