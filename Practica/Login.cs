public class Login
{
    public static void Main()
    {
        int attempts = 0;

        Console.WriteLine("Registrese");
        Console.WriteLine("Ingrese su usuario:");
        string user = Console.ReadLine();
        Console.WriteLine("Ingrese su contraseña:");
        string password = Console.ReadLine();

        string userIntent;
        string passwordIntent;
        Console.WriteLine("Bienvenido al login");

        while (attempts < 2)
        {
            Console.WriteLine("Ingrese su usuario:");
            userIntent = Console.ReadLine();
            Console.WriteLine("Ingrese su contraseña:");
            passwordIntent = Console.ReadLine();

            if (userIntent == user && passwordIntent == password)
            {
                Console.WriteLine("Bienvenido");
                break;
            }
            Console.WriteLine("Vuelve a intentarlo");
            attempts++;
        }

        if (attempts > 1)
            Console.WriteLine("Login fallido!!");
    }
}