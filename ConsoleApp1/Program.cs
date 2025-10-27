using System;

namespace ListaDoblementeLigada
{
    public class Nodo<T> where T : IComparable<T>
    {
        public T Dato { get; set; }
        public Nodo<T> Siguiente { get; set; }
        public Nodo<T> Anterior { get; set; }

        public Nodo(T dato)
        {
            Dato = dato;
            Siguiente = null;
            Anterior = null;
        }
    }
}
