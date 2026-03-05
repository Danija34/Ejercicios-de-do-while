int i = 1;
Console.WriteLine("Numero|Tipo");
do
{
    if (i % 2 == 0)
    {
        Console.WriteLine($"{i}|Es par");
    }
    else
    {
        Console.WriteLine($"{i}|Es impar");
    }
    i++;
} while (i <= 20);