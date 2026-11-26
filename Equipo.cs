using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal
{
    internal class Equipo
    {
        public string Nombre;
        public Corredor[] Corredores;   // arreglo de 4 corredores
        public ListaCircular Lista;     // orden del relevo
        public Cola Anotaciones;        // anotaciones del equipo
        public int Puntos;              // puntos acumulados en el torneo
        public int TiempoTotal;         // tiempo total en la carrera actual
        public int PenalidadesTotal;    // penalidades totales en la carrera actual

        public Equipo(string nombre)
        {
            Nombre = nombre;
            Corredores = new Corredor[4];
            Lista = new ListaCircular();
            Anotaciones = new Cola();
            Puntos = 0;
            TiempoTotal = 0;
            PenalidadesTotal = 0;
        }

        // Crea la lista circular con el orden actual del arreglo
        public void ArmarLista()
        {
            Lista = new ListaCircular();

            for (int i = 0; i < Corredores.Length; i++)
            {
                Lista.Agregar(Corredores[i]);
            }
        }

        // Reordena los corredores al azar y vuelve a armar la lista
        public void Reordenar(Random rnd)
        {
            for (int k = 0; k < 10; k++)
            {
                int i = rnd.Next(4);
                int j = rnd.Next(4);
                Algoritmos.Intercambiar(ref Corredores[i], ref Corredores[j]);
            }
            ArmarLista();
        }

        // Suma el tiempo y las penalidades de los 4 corredores
        public void CalcularTotales()
        {
            TiempoTotal = 0;
            PenalidadesTotal = 0;

            for (int i = 0; i < Corredores.Length; i++)
            {
                TiempoTotal = TiempoTotal + Corredores[i].Tiempo;
                PenalidadesTotal = PenalidadesTotal + Corredores[i].Penalidades;
            }
        }

        // Suma puntos al equipo y los guarda en la cola de anotaciones
        public void SumarPuntos(int puntos)
        {
            Puntos = Puntos + puntos;
            Anotaciones.push(puntos);
        }

        // Indica si el corredor pertenece a este equipo
        public bool TieneCorredor(Corredor corredor)
        {
            for (int i = 0; i < Corredores.Length; i++)
            {
                if (Corredores[i] == corredor)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
