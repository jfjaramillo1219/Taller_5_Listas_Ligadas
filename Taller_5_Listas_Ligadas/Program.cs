// File: Program.cs
using System;

namespace Taller_5_Listas_Ligadas
{
    class Program
    {
        static void Main(string[] args)
        {
            // Initializing the list using string to test with colors
            DoublyLinkedList<string> colorList = new DoublyLinkedList<string>();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Taller #5: Listas Ligadas (SaaS ITM) ---");
                Console.WriteLine("1. Adicionar");
                Console.WriteLine("2. Mostrar hacia adelante");
                Console.WriteLine("3. Mostrar hacia atras");
                Console.WriteLine("4. Ordenar descendentemente");
                Console.WriteLine("5. Mostrar la(s) moda(s)");
                Console.WriteLine("6. Mostrar grafico");
                Console.WriteLine("7. Existe");
                Console.WriteLine("8. Eliminar una ocurrencia");
                Console.WriteLine("9. Eliminar todas las ocurrencias");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");

                string? choice = Console.ReadLine();
                string? input;

                switch (choice)
                {
                    case "1":
                        Console.Write("Ingrese valor (separe varios con coma): ");
                        input = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(input))
                        {
                            // Splits the input string by commas to add multiple elements at once
                            string[] items = input.Split(',');
                            foreach (string item in items)
                            {
                                string cleanedItem = item.Trim();
                                // Adds each element individually if it's not empty
                                if (!string.IsNullOrWhiteSpace(cleanedItem))
                                {
                                    colorList.Add(cleanedItem);
                                }
                            }
                            Console.WriteLine("Elemento(s) adicionado(s).");
                        }
                        break;
                    case "2":
                        colorList.ShowForward();
                        break;
                    case "3":
                        colorList.ShowBackward();
                        break;
                    case "4":
                        colorList.SortDescending();
                        Console.WriteLine("Orden de la lista invertido fisicamente.");
                        break;
                    case "5":
                        colorList.ShowModes();
                        break;
                    case "6":
                        colorList.ShowGraph();
                        break;
                    case "7":
                        Console.Write("Buscar: ");
                        input = Console.ReadLine();
                        if (input != null)
                            Console.WriteLine(colorList.Exists(input.Trim()) ? "Resultado: SI EXISTE." : "Resultado: NO EXISTE.");
                        break;
                    case "8":
                        Console.Write("Eliminar (primera ocurrencia): ");
                        input = Console.ReadLine();
                        if (input != null)
                            Console.WriteLine(colorList.DeleteOne(input.Trim()) ? "Eliminado." : "No encontrado.");
                        break;
                    case "9":
                        Console.Write("Eliminar (todas las ocurrencias): ");
                        input = Console.ReadLine();
                        if (input != null)
                        {
                            colorList.DeleteAll(input.Trim());
                            Console.WriteLine("Ocurrencias eliminadas satisfactoriamente.");
                        }
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
        }
    }
}