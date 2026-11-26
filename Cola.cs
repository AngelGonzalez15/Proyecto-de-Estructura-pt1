using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal
{
    internal class Cola
    {
        private NodoCola cabeza;   // primera anotacion
        private NodoCola cola;    // ultima anotacion

        public Cola()
        {
            cabeza = cola = null;
        }

        // Indica si la cola no tiene anotaciones
        public bool EsVacia()
        {
            return cabeza == null;
        }

        // Agrega una anotacion al final de la cola
        public void push(int puntos)
        {
            NodoCola nuevoNodo = new NodoCola(puntos);

            if (EsVacia())
            {
                cabeza = cola = nuevoNodo;
            }
            else
            {
                cola.Siguiente = nuevoNodo;
                cola = nuevoNodo;
            }
        }

        // Imprime las anotaciones en el orden en que se hicieron
        public void Imprimir()
        {
            NodoCola auxiliar = cabeza;
            int numero = 1;

            while (auxiliar != null)
            {
                Console.WriteLine("  Anotacion " + numero + ": " + auxiliar.Puntos + " puntos");
                auxiliar = auxiliar.Siguiente;
                numero++;
            }
        }
    }
}
