using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal
{
    internal class NodoCola
    {    
            public int Puntos;
            public NodoCola Siguiente;
            public NodoCola(int puntos)
            {
                Puntos = puntos;
                Siguiente = null;
            }
    }
}
