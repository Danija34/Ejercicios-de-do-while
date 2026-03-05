int numero;
int i = 1;
Console.Write("Que tabla desea multiplicar: ");
numero = int.Parse(Console.ReadLine());
Console.WriteLine($"Tabla del {numero}:");
do
{
    int resultado = numero * i;
    Console.WriteLine($"{numero}X{i}={resultado}");
    i++;
} while (i <= 10);
