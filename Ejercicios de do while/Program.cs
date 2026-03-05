using System.Reflection.Emit;
int opciones;
do
{
    Console.WriteLine("MENÚ opciones 0,1,2");
    Console.WriteLine("Opcion. 1 Mostrar saludo");
    Console.WriteLine("Opcion 2 Mostrar numero aleatorio");
    Console.WriteLine("Opcion 0 Salir");
    opciones = int.Parse(Console.ReadLine());

    switch (opciones)
    {
        case 1:
            {
                Console.WriteLine("Hola");
                break;
            }
        case 2:
            {
                Console.WriteLine("1");
                break;
            }
        case 0:
            {
                Console.WriteLine("Salir");
                break;
            }
        default:
            {
                Console.WriteLine("Opcion invalida");
                break;
            }
    }
} while (opciones != 0);