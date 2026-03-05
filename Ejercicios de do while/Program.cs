int i = 1;
int contador = 0;
do
{
    contador++;
    Console.WriteLine($"Contador numero:{i}");
    i++;
} while (i <= 50);
Console.WriteLine($"La cantidad de numeros total es:{contador}");