while (true)
{
    Console.Clear();

    Console.WriteLine("--- MENU ---");
    Console.WriteLine("1 - Ingresar numero");
    Console.WriteLine("2 - Salir");
    Console.Write("Opcion: ");

    string? opcion = Console.ReadLine();
    switch (opcion)
    {
        case "1":

            Console.WriteLine("Ingrese un numero: ");
            string? textoIngre = Console.ReadLine();

            bool esNumero = int.TryParse(textoIngre, out int numero);
            if (esNumero && numero > 0)
            {
                string numeroInver = "";

                for (int i = textoIngre!.Length - 1; i >= 0; i--)
                {
                    numeroInver += textoIngre[i];
                }

                Console.WriteLine($"numero invertido: {numeroInver}");
            }
            else
            {
                Console.WriteLine("Debe ingresar un numero mayor a 0");
                Console.WriteLine("Se volvera al menu");
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

            break;

        case "2":
            Console.WriteLine("Saliendo del programa...");
            return;

        default:
            Console.WriteLine("Opcion invalida");
            Console.ReadKey();
            break;
    }

}