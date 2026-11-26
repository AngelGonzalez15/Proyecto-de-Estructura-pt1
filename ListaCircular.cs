using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal
{
    internal class ListaCircular
    {
        private Corredor cabeza;     // primer corredor
        private Corredor cola;     // ultimo corredor
        private Corredor _actual;   // corredor al que le toca correr

        public ListaCircular()
        {
            cabeza = cola = _actual = null;
        }

        // Indica si la lista no tiene corredores
        public bool EsVacia()
        {
            return cabeza == null;
        }

        // El ultimo corredor apunta al primero
        private void CerrarCirculo()
        {
            cola.Siguiente = cabeza;
        }

        // Agrega un corredor al final de la lista
        public void AgregarPorCola(Corredor nuevoNodo)
        {
            if (EsVacia())
            {
                cabeza = cola = _actual = nuevoNodo;
            }
            else
            {
                cola.Siguiente = nuevoNodo;
                cola = nuevoNodo;
            }
            CerrarCirculo();
        }

        // Devuelve el corredor al que le toca correr y pasa el turno al siguiente
        public Corredor Avanzar()
        {
            Corredor corredor = _actual;
            _actual = _actual.Siguiente;
            return corredor;
        }

        // Imprime el orden del relevo (una sola vuelta)
        public void Imprimir()
        {
            if (EsVacia())
                return;

            Corredor auxiliar = cabeza;

            do
            {
                Console.Write(auxiliar.Nombre + " -> ");
                auxiliar = auxiliar.Siguiente;
            } while (auxiliar != cabeza);

            Console.WriteLine("(vuelve a " + cabeza.Nombre + ")");
        }
    }
}
