int numero;
int sumatotal = 0;
int contador = 0;
double promedio = 0;
Console.WriteLine("Se le mostrara el calculo de suma,cantida,promedio(Ingrese 0 para finalizar)");
do
{
    Console.Write("Ingrese un numero: ");
    numero = int.Parse(Console.ReadLine());
    if (numero != 0)
    {
        sumatotal += numero;
        contador++;
    }
} while (numero != 0);
if (contador > 0)
{
    promedio = sumatotal / contador;
}
Console.WriteLine($"Suma total: {sumatotal}");
Console.WriteLine($"Cantidad de numeros ingresados: {contador}");
Console.WriteLine($"Promedio: {promedio}");