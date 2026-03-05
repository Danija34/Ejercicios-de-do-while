int numero;
do
{
    Console.Write("Ingrese numeros positivos(Ingrese un numero negativo para validar): ");
    numero = int.Parse(Console.ReadLine());
    if (numero <= 0)
    {
        Console.WriteLine("Error");
    }
} while (numero >= 0);
Console.WriteLine($"El numero valido ingresado es :{numero}");