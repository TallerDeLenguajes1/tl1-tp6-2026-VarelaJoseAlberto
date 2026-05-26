using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("=== EJERCICIO 5 - EXPRESIONES REGULARES ===");
            Console.WriteLine("1 - Validar URL");
            Console.WriteLine("2 - Validar Email");
            Console.WriteLine("3 - Salir");

            Console.Write("Opcion: ");
            string? input = Console.ReadLine();

            bool ok = int.TryParse(input, out int opcion);

            if (!ok)
            {
                Console.WriteLine("Error: debe ingresar un numero.");
                Console.ReadKey();
                continue;
            }

            switch (opcion)
            {
                case 1:
                {
                    Console.Write("Ingrese una URL: ");
                    string? url = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(url))
                    {
                        Console.WriteLine("Error: la URL no puede estar vacia.");
                        Console.ReadKey();
                        break;
                    }

                    string pattern = @"^(https?:\/\/)?([\w\-]+\.)+[\w\-]{2,}(\/.*)?$";

                    bool esValida = Regex.IsMatch(url, pattern);

                    if (esValida)
                        Console.WriteLine("URL valida.");
                    else
                        Console.WriteLine("URL NO valida.");

                    Console.ReadKey();
                    break;
                }

                case 2:
                {
                    Console.Write("Ingrese un email: ");
                    string? email = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        Console.WriteLine("Error: el email no puede estar vacio.");
                        Console.ReadKey();
                        break;
                    }

                    string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                    bool esValido = Regex.IsMatch(email, pattern);

                    if (esValido)
                        Console.WriteLine("Email valido.");
                    else
                        Console.WriteLine("Email NO valido.");

                    Console.ReadKey();
                    break;
                }

                case 3:
                    Console.WriteLine("Saliendo...");
                    return;

                default:
                    Console.WriteLine("Opcion invalida.");
                    Console.ReadKey();
                    break;
            }
        }
    }
}