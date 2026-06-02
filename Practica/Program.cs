bool retry = true;

while (retry)
{

    Console.WriteLine("Que quieres hacer?");
    Console.WriteLine("1. Buscador 2. Login 3. Retos 4. Herencia 5. Linq");
    string opcion = Console.ReadLine();
   
    switch(opcion)
    {
        case "1":
            Buscador.Main();
            break;
        case "2":
            Login.Main();
            break;
        case "3":
            Retos.Main();
            break;
        case "4":
            Herencia.Main();
            break;
        case "5":
            Linq.Main();
            break;
        default:
            Console.WriteLine("Opción no válida");
            break;
    }

    Console.WriteLine("\n¿Quiere hacer algo más? (s/n)");
    retry = Console.ReadLine().ToLower() == "s";
}

Console.WriteLine("\nHasta luego!!");