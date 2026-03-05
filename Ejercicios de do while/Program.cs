int numero;
int numeromayor = 0;
Console.WriteLine("Ingrese numeros(Prseione 0 para salir ademas se le mostrara cual numeros es mayor)");
do
{
    Console.WriteLine("Ingrese un numero");
    numero = int.Parse(Console.ReadLine());
    if (numero != 0)
    {
        if (numero > numeromayor)
        {
            numeromayor = numero;
        }
    }
} while (numero != 0);
Console.WriteLine($"El numero mayor ingresado fue : {numeromayor}");