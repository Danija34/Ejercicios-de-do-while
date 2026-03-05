int contador = 1;
double sumatotal = 0;
Console.WriteLine("Suma de 5 numeros");
do
{
    Console.WriteLine($"Ingrese 5 numeros:{contador}");
    double numeroingresado = double.Parse(Console.ReadLine());
    sumatotal = sumatotal + numeroingresado;
    contador++;
} while (contador <= 5);
Console.WriteLine($"La suma total de los numeros es:{sumatotal}");