int i = 1;
int tabla = 5;
Console.WriteLine($"Tabla de multiplicar del:{tabla}");
do
{
    int resultado = tabla * i;
    Console.WriteLine($"{tabla}x{i}={resultado}");
    i++;
} while (i <= 10);