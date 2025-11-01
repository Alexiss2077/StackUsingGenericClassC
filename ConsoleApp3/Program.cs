//stack generica
using System;
using System.Collections.Generic; // Necesario para usar Stack<T>      

///
class Program
{
    static void Main()
    {
        // Creamos una pila de enteros usando la clase genérica Stack<int>
        Stack<int> pila = new Stack<int>();

        int opcion;

        do
        {
            Console.WriteLine("===== MENÚ PILA (USANDO Stack<T>) =====");
            Console.WriteLine("1. Agregar (Push)");
            Console.WriteLine("2. Quitar (Pop)");
            Console.WriteLine("3. Mostrar pila");
            Console.WriteLine("4. Ver tope (Peek)");
            Console.WriteLine("5. Buscar un valor específico en la pila (Contains)");
            Console.WriteLine("6. Salir");
            Console.Write("Elige una opción: ");

            // Verifica que la entrada sea un número
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida.\n");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingresa un número: ");
                    if (int.TryParse(Console.ReadLine(), out int valor))
                    {
                        pila.Push(valor); // Agregar elemento
                        Console.WriteLine($" Se agregó {valor} a la pila.\n");
                    }
                    else
                    {
                        Console.WriteLine(" Valor inválido.\n");
                    }
                    break;

                case 2:
                    if (pila.Count > 0)
                    {
                        int eliminado = pila.Pop(); // Quitar el elemento superior
                        Console.WriteLine($" Se quitó {eliminado} de la pila.\n");
                    }
                    else
                    {
                        Console.WriteLine(" La pila está vacía.\n");
                    }
                    break;

                case 3:
                    if (pila.Count > 0)
                    {
                        Console.WriteLine("\n Contenido actual de la pila:");
                        foreach (int n in pila)
                        {
                            Console.WriteLine($"[ {n} ]");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine(" La pila está vacía.\n");
                    }
                    break;

                case 4:
                    if (pila.Count > 0)
                    {
                        Console.WriteLine($" Elemento en el tope: {pila.Peek()}\n");
                    }
                    else
                    {
                        Console.WriteLine(" La pila está vacía.\n");
                    }
                    break;

                case 5:
                    int buscarValor;
                    Console.WriteLine("ingresa el valor a buscar en la pila: ");
                    buscarValor = int.Parse(Console.ReadLine());
                    if (pila.Contains(buscarValor))
                    {
                        Console.WriteLine($"El valor {buscarValor} se encuentra en la pila.\n");
                    }
                    else
                    {
                        Console.WriteLine($"El valor {buscarValor} NO se encuentra en la pila.\n");
                    }
                    break;



                case 6:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.\n");
                    break;
            }

        } while (opcion != 6);
    }
}

