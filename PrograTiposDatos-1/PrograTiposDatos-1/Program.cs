

// Tipos de datos en C#

int numeroEntero = 42; // Tipo de dato entero  32 bit
long numeroLargo = 1234567890123L; // Tipo de dato long 64 bit
byte numeroByte = 255; // Tipo de dato byte 8 bit
short numeroCorto = 32767; // Tipo de dato short 16 bit

float flotante = 3.14f; // Tipo de dato float 32 bit
double doble = 3.14159265359; // Tipo de dato double 64 bit
decimal decimalPreciso = 19.99m; // Tipo de dato decimal 128 bit

char caracter = 'B'; // Tipo de dato char 16 bit
string nombre = "Juan"; // Tipo de dato string
string apellido = "Pérez";

bool esVerdadero = true; // Tipo de dato bool

var variable = 100; // Tipo de dato val (inmutable) 
variable = 600; // No se puede cambiar el tipo de dato

dynamic variableDinamica = "Hola"; // Tipo de dato dynamic (mutable)
variableDinamica = 123; // Se puede cambiar el tipo de dato
variableDinamica = true; // Se puede cambiar el tipo de dato
variableDinamica = 45.67; // Se puede cambiar el tipo de dato       
variableDinamica = 'A'; // Se puede cambiar el tipo de dato

// Imprimir los valores y tipos de datos
Console.WriteLine(numeroEntero);
Console.WriteLine("Nombre:" + nombre + " Apellido:" + apellido);  // contatenación
Console.WriteLine("Edad: " + numeroEntero);
Console.WriteLine("Nombre 1: {0} Apellido 2: {1}", nombre, apellido); // referencia con indice
Console.WriteLine($"Nombre:{nombre} Apellido: {apellido}");  // interpolación

float num1, num2, total;

num1 = 0;
num2 = 0;
total = 0;
nombre = "";
apellido = string.Empty;

Console.WriteLine("Digite un numero");
num1 = float.Parse(Console.ReadLine());
Console.WriteLine("Digite otro numero");
num2 = float.Parse(Console.ReadLine());

total = num1 + num2;
Console.WriteLine($"La suma de {num1} + {num2} = {num1 + num2} ");
total = num1 - num2;
Console.WriteLine($"La suma de {num1} - {num2} = {total} ");
total = num1 / num2;
Console.WriteLine($"La suma de {num1} / {num2} = {total} ");
total = num1 * num2;
Console.WriteLine($"La suma de {num1} * {num2} = {total} ");



//Salario

Console.WriteLine("Digite su nombre");
string nombreEmpleado = Console.ReadLine();
Console.WriteLine("Digite su salario");
float salario = float.Parse(Console.ReadLine());

Console.WriteLine($"El empleado {nombreEmpleado} tiene un salario de {salario * 1.13f}");


//condicionales 

//If

if (salario >= 0 || salario <= 50)
{

    Console.WriteLine("Salario bajo");
}
else if (salario > 50 || salario <= 100)
{

    Console.WriteLine("Salario medio");
}
else if (salario > 100)
{

    Console.WriteLine("Salario alto");

}


//Switch

//Ciclos

//While


while (true)
    if (num1 > 0 && num2 > 0)
    {

        if (num1 == num2)
        {

            Console.WriteLine("Numeros iguales");

        }
        else if (num1 > num2)
        {

            Console.WriteLine("Num1 es mayor");

        }
        else
        {

            Console.WriteLine("num2 es mayor");

        }
        break;

    }

int x = 0;

while (x <= 10)
{

    Console.WriteLine(x);
    x = x + 1; // contador, tambien se puede poner x++ para restar x-- / x+=1 es un acumulador

}

// For

for (int i = 0; i < 10; i++)
{

}