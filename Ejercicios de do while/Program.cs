int i = 1;
int acumulador = 0;
do
{
    acumulador = acumulador + i;
    int suma = i + i;
    Console.WriteLine($"Numero actual:{i}suma acumulada:{acumulador}");
    i++;
} while (i <= 10);
Console.WriteLine($"La suma total es de:{acumulador}");