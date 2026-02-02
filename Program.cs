using System;
using System.Collections.Generic;

class ProgramaAtraccion
{
    static void Main(string[] args)
    {
        Queue<string> colaPersonas = new Queue<string>();
        int totalAsientos = 30;
        int opcion;

        do
        {
            Console.WriteLine("\n--- SISTEMA DE ASIGNACIÓN DE ASIENTOS ---");
            Console.WriteLine("1. Registrar persona");
            Console.WriteLine("2. Mostrar cola");
            Console.WriteLine("3. Asignar asiento");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    if (colaPersonas.Count < totalAsientos)
                    {
                        Console.Write("Ingrese el nombre de la persona: ");
                        string nombre = Console.ReadLine();
                        colaPersonas.Enqueue(nombre);
                        Console.WriteLine("Persona registrada correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("Todos los asientos han sido vendidos.");
                    }
                    break;

                case 2:
                    Console.WriteLine("\nPersonas en la cola:");
                    foreach (var persona in colaPersonas)
                    {
                        Console.WriteLine(persona);
                    }
                    break;

                case 3:
                    if (colaPersonas.Count > 0)
                    {
                        string atendido = colaPersonas.Dequeue();
                        Console.WriteLine($"Asiento asignado a: {atendido}");
                        Console.WriteLine($"Asientos restantes: {totalAsientos - colaPersonas.Count}");
                    }
                    else
                    {
                        Console.WriteLine("No hay personas en la cola.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 4);
    }
}
