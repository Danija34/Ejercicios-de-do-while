int numero;
int contador = 0;
Console.WriteLine("Ingrese numeros se le mostraran cuales son pares(Presione 0 para finalizar)");
do
{
    Console.Write("Ingrese un numero: ");
    numero = int.Parse(Console.ReadLine());
    if (numero != 0 && numero % 2 == 0)
    {
        contador++;
    }
} while (numero != 0);
Console.WriteLine($"Cantidad de numeros pares ingresados : {contador}");