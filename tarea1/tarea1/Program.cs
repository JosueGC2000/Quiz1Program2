using System;

class Program
{
    static void MostrarMensajeBienvenida(string nombre) { 
        Console.WriteLine($"Bienvenido al programa, {nombre}!");
    }
    public static void Main(string[] args)
    {
        // número cedula y nombre del empleado, tipo de empleado debe digitar un código de 1 a 3 (Correspondiendo a: 1-Operario 2-Tecnico  3-Profesional), cantidad horas laboradas, precio por hora.  
        Console.WriteLine("Ingrese la cedula del empleado: ");
        int cedula = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese el nombre del empleado: ");
        string nombre = Console.ReadLine();
        Console.WriteLine("Ingrese el tipo de empleado en formato numero: 1-Operario 2-Tecnico  3-Profesional");
        int tipo = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese la cantidad de horas laboradas: ");
        int horas = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese el precio por hora: ");
        double precio = double.Parse(Console.ReadLine());

        MostrarMensajeBienvenida(nombre);

        // Menu principar para calcular el salario ordinario, aumento, salario bruto, deducciones y salario neto y mostrar los datos
        Console.WriteLine("Ingrese cualquier numero para iniciar programa o 7 para cancelar: ");
        int option = int.Parse(Console.ReadLine());

        // Variables to store calculations
        double salarioOrdinario = 0;
        double aumento = 0;

        // Menu principal
        while (option != 7)
        {
            Console.WriteLine("Menu principal");
            Console.WriteLine("1. Calcular salario ordinario");
            Console.WriteLine("2. Calcular aumento");
            Console.WriteLine("3. Calcular salario bruto");
            Console.WriteLine("4. Calcular deducciones");
            Console.WriteLine("5. Calcular salario neto");
            Console.WriteLine("6. Mostrar datos");
            Console.WriteLine("7. Salir");
            Console.WriteLine("Ingrese una opcion: ");
            option = int.Parse(Console.ReadLine());
            switch (option)
            {
                case 1:
                    salarioOrdinario = horas * precio;
                    Console.WriteLine("El salario ordinario es: " + salarioOrdinario);
                    break;
                case 2:
                    if (salarioOrdinario == 0)
                    {
                        Console.WriteLine("Debe calcular el salario ordinario primero (opcion 1)");
                    }
                    else
                    {
                        if (tipo == 1)
                        {
                            aumento = salarioOrdinario * 0.15;
                        }
                        else if (tipo == 2)
                        {
                            aumento = salarioOrdinario * 0.10;
                        }
                        else if (tipo == 3)
                        {
                            aumento = salarioOrdinario * 0.05;
                        }
                        Console.WriteLine("El aumento es: " + aumento);
                    }
                    break;
                case 3:
                    if (salarioOrdinario == 0)
                    {
                        Console.WriteLine("Debe calcular el salario ordinario primero (opcion 1)");
                    }
                    else if (aumento == 0)
                    {
                        Console.WriteLine("Debe calcular el aumento primero (opcion 2)");
                    }
                    else
                    {
                        double salarioBruto = salarioOrdinario + aumento;
                        Console.WriteLine("El salario bruto es: " + salarioBruto);
                    }
                    break;
                case 4:
                    if (salarioOrdinario == 0)
                    {
                        Console.WriteLine("Debe calcular el salario ordinario primero (opcion 1)");
                    }
                    else if (aumento == 0)
                    {
                        Console.WriteLine("Debe calcular el aumento primero (opcion 2)");
                    }
                    else
                    {
                        double deducciones = (salarioOrdinario + aumento) * 0.0917;
                        Console.WriteLine("Las deducciones son: " + deducciones);
                    }
                    break;
                case 5:
                    if (salarioOrdinario == 0)
                    {
                        Console.WriteLine("Debe calcular el salario ordinario primero (opcion 1)");
                    }
                    else if (aumento == 0)
                    {
                        Console.WriteLine("Debe calcular el aumento primero (opcion 2)");
                    }
                    else
                    {
                        double salarioNeto = (salarioOrdinario + aumento) - ((salarioOrdinario + aumento) * 0.0917);
                    }
                    break;
                case 6:
                    Console.WriteLine("Cedula: " + cedula);
                    Console.WriteLine("Nombre: " + nombre);
                    Console.WriteLine("Tipo: " + tipo);
                    Console.WriteLine("Salario ordinario: " + salarioOrdinario);
                    Console.WriteLine("Aumento: " + aumento);
                    Console.WriteLine("Salario bruto: " + (salarioOrdinario + aumento));
                    Console.WriteLine("Deducciones: " + ((salarioOrdinario + aumento) * 0.0917));
                    Console.WriteLine("Salario neto: " + ((salarioOrdinario + aumento) - ((salarioOrdinario + aumento) * 0.0917)));
                    Console.WriteLine("Precio por hora: " + precio);
                    Console.WriteLine("Cantidad de horas: " + horas);
                    break;
                case 7:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }
        }

    }
}