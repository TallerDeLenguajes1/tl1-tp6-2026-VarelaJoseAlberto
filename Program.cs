while (true)
{
    Console.Clear();

    Console.WriteLine("--- Calculadora V1 ---");
    Console.WriteLine("1 - Sumar");
    Console.WriteLine("2 - Restar");
    Console.WriteLine("3- Multiplicar");
    Console.WriteLine("4- Dividir");
    Console.WriteLine("5 - Salir");

    Console.Write("Opcion: ");
    string? input = Console.ReadLine();

    bool opcionOK = int.TryParse(input, out int opcion);

    if (!opcionOK)
    {
        Console.WriteLine("Erro: la opcion solo puede ser numerico");
        Console.ReadKey();
        continue;
    }

    double resultado = 0.0;

     switch (opcion)
    {
        case 1:
        case 2:
        case 3:
        case 4:

            Console.WriteLine("Ingrese el primer numero:");
            string? texto1 = Console.ReadLine();

            Console.WriteLine("Ingrese el segundo numero:");
            string? texto2 = Console.ReadLine();

            bool numPr = double.TryParse(texto1, out double num1);
            bool numSe = double.TryParse(texto2, out double num2);

            if (!numPr || !numSe)
            {
                Console.WriteLine("Error: entrada invalida");
                Console.ReadKey();
                continue;
            }

            if (opcion == 1) resultado = num1 + num2;
            if (opcion == 2) resultado = num1 - num2;
            if (opcion == 3) resultado = num1 * num2;

            if (opcion == 4)
            {
                if (num2 == 0)
                {
                    Console.WriteLine("No se puede dividir por 0");
                    Console.ReadKey();
                    continue;
                }

                resultado = num1 / num2;
            }

            break;
        case 5:
            Console.WriteLine("Saliendo...");
            break;
        default:
            Console.WriteLine("Opcion invalida... Presione una tecla para continuar...");
            Console.ReadKey();
            continue;
    }

    Console.WriteLine($"Resultado: {resultado}");
    Console.WriteLine("Presione una tecla para continuar...");
    Console.ReadKey();
}