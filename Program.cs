while (true)
{
    Console.Clear();

    Console.WriteLine("--- Calculadora V1.2 ---");
    Console.WriteLine("1 - Sumar");
    Console.WriteLine("2 - Restar");
    Console.WriteLine("3 - Multiplicar");
    Console.WriteLine("4 - Dividir");
    Console.WriteLine("5 - Valor absoluto");
    Console.WriteLine("6 - Cuadrado");
    Console.WriteLine("7 - Raiz cuadrada");
    Console.WriteLine("8 - Seno");
    Console.WriteLine("9 - Coseno");
    Console.WriteLine("10 - Parte entera");
    Console.WriteLine("11 - Maximo");
    Console.WriteLine("12 - Minimo");
    Console.WriteLine("13 - Salir");

    Console.Write("Opcion: ");
    string? input = Console.ReadLine();

    bool opcionOK = int.TryParse(input, out int opcion);

    if (!opcionOK)
    {
        Console.WriteLine("Erro: la opcion solo puede ser numerica");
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
        case 11:
        case 12:

            Console.WriteLine("Ingrese el primer numero (use coma para decimales):");
            string? texto1 = Console.ReadLine();

            Console.WriteLine("Ingrese el segundo numero (use coma para decimales):");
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

            if (opcion == 11) resultado = Math.Max(num1, num2);
            if (opcion == 12) resultado = Math.Min(num1, num2);
            break;

        case 5:
        case 6:
        case 7:
        case 8:
        case 9:
        case 10:
            Console.WriteLine("Ingrese el numero (use coma para decimales):");
            string? texto3 = Console.ReadLine();

            bool numTe = double.TryParse(texto3, out double num3);
            if (!numTe)
            {
                Console.WriteLine("Error: entrada invalida");
                Console.ReadKey();
                continue;
            }

            if (opcion == 5) resultado = Math.Abs(num3);
            if (opcion == 6) resultado = num3 * num3;
            if (opcion == 7)
            {
                if (num3 < 0)
                {
                    Console.WriteLine("No se puede calcular la raiz cuadrada de un numero negativo");
                    Console.ReadKey();
                    continue;
                }
                resultado = Math.Sqrt(num3);
            }
            if (opcion == 8) resultado = Math.Sin(num3);
            if (opcion == 9) resultado = Math.Cos(num3);
            if (opcion == 10) resultado = Math.Truncate(num3);
            break;

        case 13:
            Console.WriteLine("Saliendo...");
            return;
            
        default:
            Console.WriteLine("Opcion invalida... Presione una tecla para continuar...");
            Console.ReadKey();
            continue;
    }

    Console.WriteLine($"Resultado: {resultado}");
    Console.WriteLine("Presione una tecla para continuar...");
    Console.ReadKey();
}