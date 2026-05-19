Console.WriteLine("Ingrese un numero: ");
string textoIngre = Console.ReadLine();
bool esNumero = int.TryParse(textoIngre, out int numero);

if (esNumero && numero > 0)
{
    string numeroInver = "";

    for (int i = textoIngre.Length - 1; i >= 0; i--)
    {
        numeroInver += textoIngre[i];
    }

    Console.WriteLine($"numero invertio: {numeroInver}");
}
else
{
    Console.WriteLine("Debe ingresar un numero mayor a 0");
}