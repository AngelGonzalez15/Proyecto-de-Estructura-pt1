using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal
{
    internal class Corredor
    {
        public int Dorsal { get; set; }
        public string Nombre { get; set; }
        public int Tiempo { get; set; }           // tiempo del tramo (incluye la penalidad)
        public int Penalidades { get; set; }      // segundos de penalidad
        public Corredor Siguiente { get; set; }   // siguiente nodo de la lista circular

        public Corredor(int dorsal, string nombre)
        {
            Dorsal = dorsal;
            Nombre = nombre;
            Tiempo = 0;
            Penalidades = 0;
            Siguiente = null;
        }
    }
}
