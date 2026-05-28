public class Retos()
{
    public static void Main()
    {
        Console.WriteLine("Suma");
        Console.WriteLine("Número 1");
        int numeroUno = int.Parse(Console.ReadLine());
        Console.WriteLine("Número 2");
        int numeroDos = int.Parse(Console.ReadLine()); ;
        int resultadoSuma = numeroUno + numeroDos;
        Console.WriteLine($"La suma es: {resultadoSuma}");

        Console.WriteLine("\nPar o impar");
        int parImpar = int.Parse(Console.ReadLine()); ;

        if (parImpar % 2 == 0)
            Console.WriteLine("Es par");
        else
            Console.WriteLine("No es par");

        Console.WriteLine("\nCuenta regresiva");

        int contador = 10;
        while(contador >= 0)
            Console.WriteLine(contador--);
    }
}