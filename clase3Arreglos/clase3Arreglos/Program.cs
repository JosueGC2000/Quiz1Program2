// ciclo for

for (int i = 0; i < 10; i++) // i++ es igual a i = i + 1 contador
{
    Console.WriteLine($"El valor de i es: {i}");
}

// ciclo for 
float suma = 0f;
float promedio = 0f;
decimal numero = 0m;

for (int x = 0; x <= 10; x++)  // i++ es igual a i = i + 1 contador
{
    ¨suma +=+ x; // suma = suma + i 
    Console.WriteLine($"El valor de x es: {x}");
}

Random random = new Random();

float n1 = random.Next(1, 10);
float n2 = random.Next(1, 10);

int operacion = random.Next(1, 4);

switch (operacion)
{
    case 1:
        Console.WriteLine($"{n1} + {n2} = ?");  // suma
        break;
    case 2:
        Console.WriteLine($"{n1} - {n2} = ?"); // resta
        break;
    case 3:
        Console.WriteLine($"{n1} * {n2} = ?");  // multiplicacion
        break;
    case 4:
        Console.WriteLine($"{n1} / {n2} = ?");  // division
        break;
    default:
        Console.WriteLine("Operacion no valida");
        break;
}


Random random = new Random();
string seguir = "";
int i = 0;
Boolean salida = true;
Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("Bienvenido al juego, cuando desee salir ingresre la palabra salir");
do
{
    float n1 = random.Next(1, 50);
    float n2 = random.Next(1, 50);

    int operacion = random.Next(1, 4);

    float resultado = 0;
    Console.ForegroundColor = ConsoleColor.White;
    switch (operacion)
    {
        case 1:
            Console.WriteLine($"{n1} + {n2} = ?");  // suma
            resultado = n1 + n2;
            break;
        case 2:
            Console.WriteLine($"{n1} - {n2} = ?"); // resta
            resultado = n1 - n2;
            break;
        case 3:
            Console.WriteLine($"{n1} * {n2} = ?");  // multiplicacion
            resultado = n1 * n2;
            break;
        case 4:
            Console.WriteLine($"{n1} / {n2} = ?");  // division
            resultado = n1 / n2;
            break;
        default:
            Console.WriteLine("Operacion no valida");
            break;
    }
    Console.Write("Ingrese el resultado de la operacion...:");
    float respuesta = float.Parse(Console.ReadLine());

    if (respuesta == resultado)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Su respuesta es correcta");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Su respuesta es incorrecta, el resultado correcto es {resultado}");
    }
    Console.WriteLine("Desea seguir jugando:(s/n) ");
    seguir = Console.ReadLine().ToLower();
    if (salida)
        salida = false;

} while (salida);