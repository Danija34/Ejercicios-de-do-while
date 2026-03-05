int numero = 1;
Console.WriteLine("Numeros y sus cuadrados");
do
{
    int cuadrado = numero * numero;
    Console.WriteLine($"{numero}|{ cuadrado}");
    numero++;
} while (numero <= 10);