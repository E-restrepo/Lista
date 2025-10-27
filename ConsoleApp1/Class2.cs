using System;

namespace ListaDoblementeLigada
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("   LISTA DOBLEMENTE LIGADA - PROYECTO C#");
            Console.WriteLine("==============================================\n");

            Console.WriteLine("Seleccione el tipo de datos para la lista:");
            Console.WriteLine("1. Enteros");
            Console.WriteLine("2. Strings (Texto)");
            Console.WriteLine("3. Decimales");
            Console.Write("\nOpción: ");

            string opcionTipo = Console.ReadLine();

            switch (opcionTipo)
            {
                case "1":
                    EjecutarMenuEnteros();
                    break;
                case "2":
                    EjecutarMenuStrings();
                    break;
                case "3":
                    EjecutarMenuDecimales();
                    break;
                default:
                    Console.WriteLine("Opción inválida. Ejecutando con enteros por defecto.");
                    EjecutarMenuEnteros();
                    break;
            }
        }

        static void EjecutarMenuEnteros()
        {
            ListaDoblementeLigada<int> lista = new ListaDoblementeLigada<int>();
            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("\nIngrese un número entero: ");
                        if (int.TryParse(Console.ReadLine(), out int numero))
                        {
                            lista.Adicionar(numero);
                            Console.WriteLine($"✓ Número {numero} agregado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido. Debe ingresar un número entero.");
                        }
                        break;

                    case "2":
                        lista.MostrarHaciaAdelante();
                        break;

                    case "3":
                        lista.MostrarHaciaAtras();
                        break;

                    case "4":
                        lista.OrdenarDescendentemente();
                        break;

                    case "5":
                        lista.MostrarModas();
                        break;

                    case "6":
                        lista.MostrarGrafico();
                        break;

                    case "7":
                        Console.Write("\nIngrese el número a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int buscar))
                        {
                            if (lista.Existe(buscar))
                            {
                                Console.WriteLine($"✓ El número {buscar} SÍ existe en la lista.");
                            }
                            else
                            {
                                Console.WriteLine($"✗ El número {buscar} NO existe en la lista.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido.");
                        }
                        break;

                    case "8":
                        Console.Write("\nIngrese el número a eliminar (una ocurrencia): ");
                        if (int.TryParse(Console.ReadLine(), out int eliminarUno))
                        {
                            if (lista.EliminarUnaOcurrencia(eliminarUno))
                            {
                                Console.WriteLine($"✓ Se eliminó una ocurrencia del número {eliminarUno}.");
                            }
                            else
                            {
                                Console.WriteLine($"✗ El número {eliminarUno} no se encontró en la lista.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido.");
                        }
                        break;

                    case "9":
                        Console.Write("\nIngrese el número a eliminar (todas las ocurrencias): ");
                        if (int.TryParse(Console.ReadLine(), out int eliminarTodos))
                        {
                            int eliminados = lista.EliminarTodasLasOcurrencias(eliminarTodos);
                            if (eliminados > 0)
                            {
                                Console.WriteLine($"✓ Se eliminaron {eliminados} ocurrencia(s) del número {eliminarTodos}.");
                            }
                            else
                            {
                                Console.WriteLine($"✗ El número {eliminarTodos} no se encontró en la lista.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido.");
                        }
                        break;

                    case "0":
                        continuar = false;
                        Console.WriteLine("\n¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("\n✗ Opción inválida. Intente nuevamente.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void EjecutarMenuStrings()
        {
            ListaDoblementeLigada<string> lista = new ListaDoblementeLigada<string>();
            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("\nIngrese un texto: ");
                        string texto = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(texto))
                        {
                            lista.Adicionar(texto.Trim());
                            Console.WriteLine($"✓ Texto '{texto}' agregado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("✗ Debe ingresar un texto válido.");
                        }
                        break;

                    case "2":
                        lista.MostrarHaciaAdelante();
                        break;

                    case "3":
                        lista.MostrarHaciaAtras();
                        break;

                    case "4":
                        lista.OrdenarDescendentemente();
                        break;

                    case "5":
                        lista.MostrarModas();
                        break;

                    case "6":
                        lista.MostrarGrafico();
                        break;

                    case "7":
                        Console.Write("\nIngrese el texto a buscar: ");
                        string buscar = Console.ReadLine();
                        if (lista.Existe(buscar))
                        {
                            Console.WriteLine($"✓ El texto '{buscar}' SÍ existe en la lista.");
                        }
                        else
                        {
                            Console.WriteLine($"✗ El texto '{buscar}' NO existe en la lista.");
                        }
                        break;

                    case "8":
                        Console.Write("\nIngrese el texto a eliminar (una ocurrencia): ");
                        string eliminarUno = Console.ReadLine();
                        if (lista.EliminarUnaOcurrencia(eliminarUno))
                        {
                            Console.WriteLine($"✓ Se eliminó una ocurrencia del texto '{eliminarUno}'.");
                        }
                        else
                        {
                            Console.WriteLine($"✗ El texto '{eliminarUno}' no se encontró en la lista.");
                        }
                        break;

                    case "9":
                        Console.Write("\nIngrese el texto a eliminar (todas las ocurrencias): ");
                        string eliminarTodos = Console.ReadLine();
                        int eliminados = lista.EliminarTodasLasOcurrencias(eliminarTodos);
                        if (eliminados > 0)
                        {
                            Console.WriteLine($"✓ Se eliminaron {eliminados} ocurrencia(s) del texto '{eliminarTodos}'.");
                        }
                        else
                        {
                            Console.WriteLine($"✗ El texto '{eliminarTodos}' no se encontró en la lista.");
                        }
                        break;

                    case "0":
                        continuar = false;
                        Console.WriteLine("\n¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("\n✗ Opción inválida. Intente nuevamente.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void EjecutarMenuDecimales()
        {
            ListaDoblementeLigada<double> lista = new ListaDoblementeLigada<double>();
            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("\nIngrese un número decimal: ");
                        if (double.TryParse(Console.ReadLine(), out double numero))
                        {
                            lista.Adicionar(numero);
                            Console.WriteLine($"✓ Número {numero} agregado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido. Debe ingresar un número decimal.");
                        }
                        break;

                    case "2":
                        lista.MostrarHaciaAdelante();
                        break;

                    case "3":
                        lista.MostrarHaciaAtras();
                        break;

                    case "4":
                        lista.OrdenarDescendentemente();
                        break;

                    case "5":
                        lista.MostrarModas();
                        break;

                    case "6":
                        lista.MostrarGrafico();
                        break;

                    case "7":
                        Console.Write("\nIngrese el número a buscar: ");
                        if (double.TryParse(Console.ReadLine(), out double buscar))
                        {
                            if (lista.Existe(buscar))
                            {
                                Console.WriteLine($"✓ El número {buscar} SÍ existe en la lista.");
                            }
                            else
                            {
                                Console.WriteLine($"✗ El número {buscar} NO existe en la lista.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido.");
                        }
                        break;

                    case "8":
                        Console.Write("\nIngrese el número a eliminar (una ocurrencia): ");
                        if (double.TryParse(Console.ReadLine(), out double eliminarUno))
                        {
                            if (lista.EliminarUnaOcurrencia(eliminarUno))
                            {
                                Console.WriteLine($"✓ Se eliminó una ocurrencia del número {eliminarUno}.");
                            }
                            else
                            {
                                Console.WriteLine($"✗ El número {eliminarUno} no se encontró en la lista.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido.");
                        }
                        break;

                    case "9":
                        Console.Write("\nIngrese el número a eliminar (todas las ocurrencias): ");
                        if (double.TryParse(Console.ReadLine(), out double eliminarTodos))
                        {
                            int eliminados = lista.EliminarTodasLasOcurrencias(eliminarTodos);
                            if (eliminados > 0)
                            {
                                Console.WriteLine($"✓ Se eliminaron {eliminados} ocurrencia(s) del número {eliminarTodos}.");
                            }
                            else
                            {
                                Console.WriteLine($"✗ El número {eliminarTodos} no se encontró en la lista.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Valor inválido.");
                        }
                        break;

                    case "0":
                        continuar = false;
                        Console.WriteLine("\n¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("\n✗ Opción inválida. Intente nuevamente.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║     LISTA DOBLEMENTE LIGADA - MENÚ         ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            Console.WriteLine("1. Adicionar");
            Console.WriteLine("2. Mostrar hacia adelante");
            Console.WriteLine("3. Mostrar hacia atrás");
            Console.WriteLine("4. Ordenar descendentemente");
            Console.WriteLine("5. Mostrar la(s) moda(s)");
            Console.WriteLine("6. Mostrar gráfico");
            Console.WriteLine("7. Existe");
            Console.WriteLine("8. Eliminar una ocurrencia");
            Console.WriteLine("9. Eliminar todas las ocurrencias");
            Console.WriteLine("0. Salir");
            Console.WriteLine("════════════════════════════════════════════");
            Console.Write("Seleccione una opción: ");
        }
    }
}