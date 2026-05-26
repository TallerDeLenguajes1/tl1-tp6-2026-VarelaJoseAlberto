while (true)
{
    Console.Clear();

    Console.WriteLine("=== Ejercicio String ===");
    Console.WriteLine("1 - Longitud de cadena");
    Console.WriteLine("2 - Concatenar cadenas");
    Console.WriteLine("3 - Subcadena");
    Console.WriteLine("4 - Operaciones con calculadora (texto)");
    Console.WriteLine("5 - Recorrer cadena (foreach)");
    Console.WriteLine("6 - Buscar palabra");
    Console.WriteLine("7 - Mayusculas y minusculas");
    Console.WriteLine("8 - Split");
    Console.WriteLine("9 - Resolver ecuacion simple");
    Console.WriteLine("10 - Salir");

    Console.Write("Opcion: ");
    string? input = Console.ReadLine();

    bool ok = int.TryParse(input, out int opcion);

    if (!ok)
    {
        Console.WriteLine("Error: debe ingresar un numero");
        Console.ReadKey();
        continue;
    }

    switch (opcion)
    {
        case 1:
            // Longitud
            Console.Write("Ingrese una cadena de texto: ");
            string? texto = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(texto))
            {
                Console.WriteLine("Error: no puede ingresar una cadena vacia.");
                Console.ReadKey();
                break;
            }

            Console.WriteLine($"La longitud de la cadena es: {texto.Length}");

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 2:
            // Concatenar
            Console.Write("Ingrese la primera cadena: ");
            string? texto1 = Console.ReadLine();

            Console.Write("Ingrese la segunda cadena: ");
            string? texto2 = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(texto1) || string.IsNullOrWhiteSpace(texto2))
            {
                Console.WriteLine("Error: ninguna de las cadenas puede estar vacia.");
                Console.ReadKey();
                break;
            }

            string resultado = texto1 + texto2;

            Console.WriteLine($"Resultado de la concatenacion: {resultado}");

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 3:
            // Subcadena
            Console.Write("Ingrese una cadena de texto: ");
            string? textoSb = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(textoSb))
            {
                Console.WriteLine("Error: la cadena no puede estar vacia.");
                Console.ReadKey();
                break;
            }

            Console.Write("Ingrese la posicion inicial: ");
            string? inputInicio = Console.ReadLine();

            Console.Write("Ingrese la cantidad de caracteres: ");
            string? inputCantidad = Console.ReadLine();

            bool okInicio = int.TryParse(inputInicio, out int inicio);
            bool okCantidad = int.TryParse(inputCantidad, out int cantidad);

            if (!okInicio || !okCantidad)
            {
                Console.WriteLine("Error: debe ingresar numeros validos.");
                Console.ReadKey();
                break;
            }

            if (inicio < 0 || inicio >= textoSb.Length)
            {
                Console.WriteLine("Error: la posicion inicial es invalida.");
                Console.ReadKey();
                break;
            }

            if (cantidad < 0 || inicio + cantidad > textoSb.Length)
            {
                Console.WriteLine("Error: la cantidad excede la longitud de la cadena.");
                Console.ReadKey();
                break;
            }

            string subcadena = textoSb.Substring(inicio, cantidad);

            Console.WriteLine($"Subcadena: {subcadena}");

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 4:
            // Calculadora con texto
            Console.Write("Ingrese el primer numero: ");
            string? input1 = Console.ReadLine();

            Console.Write("Ingrese el segundo numero: ");
            string? input2 = Console.ReadLine();

            bool ok1 = double.TryParse(input1, out double num1);
            bool ok2 = double.TryParse(input2, out double num2);

            if (!ok1 || !ok2)
            {
                Console.WriteLine("Error: debe ingresar numeros validos.");
                Console.ReadKey();
                break;
            }

            Console.WriteLine("Ingrese la operacion (+, -, *, /): ");
            string? op = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(op))
            {
                Console.WriteLine("Error: operacion invalida.");
                Console.ReadKey();
                break;
            }

            double resultado2 = 0;
            string nombreOperacion = "";

            switch (op)
            {
                case "+":
                    resultado2 = num1 + num2;
                    nombreOperacion = "suma";
                    break;

                case "-":
                    resultado2 = num1 - num2;
                    nombreOperacion = "resta";
                    break;

                case "*":
                    resultado2 = num1 * num2;
                    nombreOperacion = "multiplicacion";
                    break;

                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: no se puede dividir por cero.");
                        Console.ReadKey();
                        break;
                    }
                    resultado2 = num1 / num2;
                    nombreOperacion = "division";
                    break;

                default:
                    Console.WriteLine("Operacion invalida.");
                    Console.ReadKey();
                    break;
            }

            Console.WriteLine($"La {nombreOperacion} de {num1} y {num2} es igual a: {resultado2}");

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 5:
            // Foreach
            Console.Write("Ingrese una cadena de texto: ");
            string? textoF = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(textoF))
            {
                Console.WriteLine("Error: la cadena no puede estar vacia.");
                Console.ReadKey();
                break;
            }

            Console.WriteLine("Caracteres de la cadena:");

            foreach (char c in textoF)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 6:
            // Buscar palabra
            Console.Write("Ingrese una cadena de texto: ");
            string? textoBP = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(textoBP))
            {
                Console.WriteLine("Error: la cadena no puede estar vacia.");
                Console.ReadKey();
                break;
            }

            Console.Write("Ingrese la palabra a buscar: ");
            string? palabra = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(palabra))
            {
                Console.WriteLine("Error: la palabra a buscar no puede estar vacia.");
                Console.ReadKey();
                break;
            }

            bool encontrada = textoBP.Contains(palabra);

            if (encontrada)
            {
                Console.WriteLine($"La palabra '{palabra}' SI se encuentra en el texto.");
            }
            else
            {
                Console.WriteLine($"La palabra '{palabra}' NO se encuentra en el texto.");
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 7:
            // Mayusculas / minusculas
            Console.Write("Ingrese una cadena de texto: ");
            string? textoM = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(textoM))
            {
                Console.WriteLine("Error: la cadena no puede estar vacia.");
                Console.ReadKey();
                break;
            }

            string mayusculas = textoM.ToUpper();
            string minusculas = textoM.ToLower();

            Console.WriteLine($"En mayusculas: {mayusculas}");
            Console.WriteLine($"En minusculas: {minusculas}");

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 8:
            // Split
            Console.Write("Ingrese una cadena separada por comas (ej: uno,dos,tres): ");
            string? textoSp = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(textoSp))
            {
                Console.WriteLine("Error: la cadena no puede estar vacia.");
                Console.ReadKey();
                break;
            }

            string[] partes = textoSp.Split(',');

            Console.WriteLine("Partes de la cadena:");

            foreach (string parte in partes)
            {
                Console.WriteLine(parte.Trim());
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 9:
            // Ecuacion simple
            Console.Write("Ingrese una ecuacion simple (ej: 582+2): ");
            string? expresion = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(expresion))
            {
                Console.WriteLine("Error: la expresion no puede estar vacia.");
                Console.ReadKey();
                break;
            }

            char operador = ' ';
            int posicion = -1;

            if (expresion.Contains("+")) operador = '+';
            else if (expresion.Contains("-")) operador = '-';
            else if (expresion.Contains("*")) operador = '*';
            else if (expresion.Contains("/")) operador = '/';
            else
            {
                Console.WriteLine("Error: no se encontro operador valido.");
                Console.ReadKey();
                break;
            }

            posicion = expresion.IndexOf(operador);

            string parte1 = expresion.Substring(0, posicion);
            string parte2 = expresion.Substring(posicion + 1);

            bool ok11 = double.TryParse(parte1, out double num11);
            bool ok22 = double.TryParse(parte2, out double num22);

            if (!ok11 || !ok22)
            {
                Console.WriteLine("Error: numeros invalidos.");
                Console.ReadKey();
                break;
            }

            double resultado3 = 0;

            switch (operador)
            {
                case '+':
                    resultado3 = num11 + num22;
                    break;

                case '-':
                    resultado3 = num11 - num22;
                    break;

                case '*':
                    resultado3 = num11 * num22;
                    break;

                case '/':
                    if (num22 == 0)
                    {
                        Console.WriteLine("Error: division por cero.");
                        Console.ReadKey();
                        break;
                    }
                    resultado3 = num11 / num22;
                    break;
            }

            Console.WriteLine($"Resultado de {num11} {operador} {num22} = {resultado3}");

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
            break;

        case 10:
            Console.WriteLine("Saliendo...");
            return;

        default:
            Console.WriteLine("Opcion invalida");
            Console.ReadKey();
            break;
    }
}