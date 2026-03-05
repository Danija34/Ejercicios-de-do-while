double numero;
double sumatotal = 0;
Console.WriteLine("Suma de numeros (Ingrese 0 para finalizar)");
do
{
    Console.Write("Ingrese un numero: ");
     numero= int.Parse(Console.ReadLine());
    sumatotal += numero;
} while (numero!= 0);
Console.WriteLine($"La suma total es de:{sumatotal}");