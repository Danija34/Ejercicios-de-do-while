int numero;
int contadornumeros = 0;
Console.WriteLine("Ingrese numeros(Seleccione 0 para salir y mostrar cuantos numeros ingreso)");
do
{
    Console.WriteLine("Ingrese un numero");
    numero = int.Parse(Console.ReadLine());
    if (numero != 0)
    {
        contadornumeros++;
    }
} while (numero != 0);
Console.WriteLine($"Usted ingreso un total de {contadornumeros} numeros");