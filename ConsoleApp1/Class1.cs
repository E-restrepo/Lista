using System;
using System.Collections.Generic;
using System.Linq;

namespace ListaDoblementeLigada
{
    public class ListaDoblementeLigada<T> where T : IComparable<T>
    {
        private Nodo<T> cabeza;
        private Nodo<T> cola;
        private int contador;

        public ListaDoblementeLigada()
        {
            cabeza = null;
            cola = null;
            contador = 0;
        }

        public int Contador => contador;
        public bool EstaVacia => cabeza == null;

        public void Adicionar(T dato)
        {
            Nodo<T> nuevoNodo = new Nodo<T>(dato);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                cola = nuevoNodo;
                contador++;
                return;
            }

            if (dato.CompareTo(cabeza.Dato) < 0)
            {
                nuevoNodo.Siguiente = cabeza;
                cabeza.Anterior = nuevoNodo;
                cabeza = nuevoNodo;
                contador++;
                return;
            }

            if (dato.CompareTo(cola.Dato) >= 0)
            {
                cola.Siguiente = nuevoNodo;
                nuevoNodo.Anterior = cola;
                cola = nuevoNodo;
                contador++;
                return;
            }

            Nodo<T> actual = cabeza;
            while (actual != null && actual.Dato.CompareTo(dato) < 0)
            {
                actual = actual.Siguiente;
            }

            nuevoNodo.Siguiente = actual;
            nuevoNodo.Anterior = actual.Anterior;
            actual.Anterior.Siguiente = nuevoNodo;
            actual.Anterior = nuevoNodo;
            contador++;
        }

        public void MostrarHaciaAdelante()
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Console.WriteLine("\n=== Lista hacia adelante ===");
            Nodo<T> actual = cabeza;
            int posicion = 1;
            while (actual != null)
            {
                Console.WriteLine($"{posicion}. {actual.Dato}");
                actual = actual.Siguiente;
                posicion++;
            }
            Console.WriteLine($"Total de elementos: {contador}");
        }

        public void MostrarHaciaAtras()
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Console.WriteLine("\n=== Lista hacia atrás ===");
            Nodo<T> actual = cola;
            int posicion = 1;
            while (actual != null)
            {
                Console.WriteLine($"{posicion}. {actual.Dato}");
                actual = actual.Anterior;
                posicion++;
            }
            Console.WriteLine($"Total de elementos: {contador}");
        }

        public void OrdenarDescendentemente()
        {
            if (EstaVacia || contador == 1)
            {
                Console.WriteLine("No hay suficientes elementos para ordenar.");
                return;
            }

            Nodo<T> actual = cabeza;
            Nodo<T> temp = null;

            cola = cabeza;

            while (actual != null)
            {
                temp = actual.Anterior;
                actual.Anterior = actual.Siguiente;
                actual.Siguiente = temp;
                actual = actual.Anterior;
            }

            if (temp != null)
            {
                cabeza = temp.Anterior;
            }

            Console.WriteLine("Lista ordenada descendentemente.");
        }

        public List<T> ObtenerModas()
        {
            if (EstaVacia)
            {
                return new List<T>();
            }

            Dictionary<T, int> frecuencias = new Dictionary<T, int>();
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                if (frecuencias.ContainsKey(actual.Dato))
                {
                    frecuencias[actual.Dato]++;
                }
                else
                {
                    frecuencias[actual.Dato] = 1;
                }
                actual = actual.Siguiente;
            }

            int maxFrecuencia = frecuencias.Values.Max();

            List<T> modas = new List<T>();
            foreach (var kvp in frecuencias)
            {
                if (kvp.Value == maxFrecuencia)
                {
                    modas.Add(kvp.Key);
                }
            }

            return modas;
        }

        public void MostrarModas()
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            List<T> modas = ObtenerModas();

            Console.WriteLine("\n=== Moda(s) ===");
            if (modas.Count == 1)
            {
                Console.WriteLine($"La moda es: {modas[0]}");
            }
            else
            {
                Console.WriteLine($"Las modas son: {string.Join(", ", modas)}");
            }
        }

        public void MostrarGrafico()
        {
            if (EstaVacia)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Dictionary<T, int> frecuencias = new Dictionary<T, int>();
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                if (frecuencias.ContainsKey(actual.Dato))
                {
                    frecuencias[actual.Dato]++;
                }
                else
                {
                    frecuencias[actual.Dato] = 1;
                }
                actual = actual.Siguiente;
            }

            var frecuenciasOrdenadas = frecuencias.OrderBy(kvp => kvp.Key);

            Console.WriteLine("\n=== Gráfico de Frecuencias ===");
            foreach (var kvp in frecuenciasOrdenadas)
            {
                string asteriscos = new string('*', kvp.Value);
                Console.WriteLine($"{kvp.Key,-10} {asteriscos}");
            }
        }

        public bool Existe(T dato)
        {
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.CompareTo(dato) == 0)
                {
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public bool EliminarUnaOcurrencia(T dato)
        {
            if (EstaVacia)
            {
                return false;
            }

            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                if (actual.Dato.CompareTo(dato) == 0)
                {
                    if (actual == cabeza && actual == cola)
                    {
                        cabeza = null;
                        cola = null;
                    }
                    else if (actual == cabeza)
                    {
                        cabeza = actual.Siguiente;
                        cabeza.Anterior = null;
                    }
                    else if (actual == cola)
                    {
                        cola = actual.Anterior;
                        cola.Siguiente = null;
                    }
                    else
                    {
                        actual.Anterior.Siguiente = actual.Siguiente;
                        actual.Siguiente.Anterior = actual.Anterior;
                    }

                    contador--;
                    return true;
                }
                actual = actual.Siguiente;
            }

            return false;
        }

        public int EliminarTodasLasOcurrencias(T dato)
        {
            if (EstaVacia)
            {
                return 0;
            }

            int eliminados = 0;
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                Nodo<T> siguiente = actual.Siguiente;

                if (actual.Dato.CompareTo(dato) == 0)
                {
                    if (actual == cabeza && actual == cola)
                    {
                        cabeza = null;
                        cola = null;
                    }
                    else if (actual == cabeza)
                    {
                        cabeza = actual.Siguiente;
                        if (cabeza != null)
                        {
                            cabeza.Anterior = null;
                        }
                    }
                    else if (actual == cola)
                    {
                        cola = actual.Anterior;
                        if (cola != null)
                        {
                            cola.Siguiente = null;
                        }
                    }
                    else
                    {
                        actual.Anterior.Siguiente = actual.Siguiente;
                        actual.Siguiente.Anterior = actual.Anterior;
                    }

                    contador--;
                    eliminados++;
                }

                actual = siguiente;
            }

            return eliminados;
        }
    }
}