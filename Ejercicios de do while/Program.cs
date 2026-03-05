int intentos=0;
string contrasena = "1234";
Console.WriteLine("Ingrese su Contraseña");
do
{
    contrasena = Console.ReadLine();
    intentos++;
    if (contrasena == "1234")
    {
        Console.WriteLine("Contraseña Correcta");
    }
    else
    {
        Console.WriteLine("Contraseña Incorrecta Vuelva a intentarlo");
    }
} while (intentos <= 3);
Console.WriteLine("Limite de intentos");