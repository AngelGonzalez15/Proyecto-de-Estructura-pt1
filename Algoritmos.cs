using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal
{
    internal class Algoritmos
    {
        // Intercambia el contenido de dos variables
        public static void Intercambiar(ref Corredor valor1, ref Corredor valor2)
        {
            Corredor temporal = valor1;
            valor1 = valor2;
            valor2 = temporal;
        }

        // ORDENAMIENTO POR INTERCAMBIO: ordena de menor a mayor por Dorsal
        public static void OrdenarIntercambio(Corredor[] arreglo)
        {
            int tamanoArreglo = arreglo.Length;

            for (int pivote = 0; pivote < tamanoArreglo - 1; pivote++)
            {
                for (int j = pivote + 1; j < tamanoArreglo; j++)
                {
                    if (arreglo[pivote].Dorsal > arreglo[j].Dorsal)
                    {
                        Intercambiar(ref arreglo[pivote], ref arreglo[j]);
                    }
                }
            }
        }

        // QUICKSORT: ordena de menor a mayor por Tiempo
        public static void QuickSort(Corredor[] arreglo, int indiceInferior, int indiceSuperior)
        {
            int i, j, central;
            int pivote;

            central = (indiceInferior + indiceSuperior) / 2;
            pivote = arreglo[central].Tiempo;
            i = indiceInferior;
            j = indiceSuperior;

            do
            {
                while (arreglo[i].Tiempo < pivote) i++;
                while (arreglo[j].Tiempo > pivote) j--;

                if (i <= j)
                {
                    Intercambiar(ref arreglo[i], ref arreglo[j]);
                    i++;
                    j--;
                }
            } while (i <= j);

            if (indiceInferior < j)
                QuickSort(arreglo, indiceInferior, j);   // mismo proceso con sublista izquierda

            if (i < indiceSuperior)
                QuickSort(arreglo, i, indiceSuperior);   // mismo proceso con sublista derecha
        }

        // BUSQUEDA BINARIA por Dorsal (el arreglo debe estar ordenado por Dorsal)
        // Devuelve la posicion del corredor o -1 si no existe
        public static int BusquedaBinaria(Corredor[] arreglo, int dorsalBuscado,
            int indiceInferior, int indiceSuperior)
        {
            if (indiceSuperior < indiceInferior)
                return -1;   // el dorsal no se encuentra en el arreglo

            int centro = (indiceInferior + indiceSuperior) / 2;

            if (arreglo[centro].Dorsal == dorsalBuscado)
                return centro;
            else if (dorsalBuscado > arreglo[centro].Dorsal)
                return BusquedaBinaria(arreglo, dorsalBuscado, centro + 1, indiceSuperior);
            else
                return BusquedaBinaria(arreglo, dorsalBuscado, indiceInferior, centro - 1);
        }

        // BUSQUEDA SECUENCIAL: devuelve el corredor con el menor Tiempo
        public static Corredor MasRapido(Corredor[] arreglo)
        {
            Corredor mejor = arreglo[0];

            for (int i = 1; i < arreglo.Length; i++)
            {
                if (arreglo[i].Tiempo < mejor.Tiempo)
                {
                    mejor = arreglo[i];
                }
            }
            return mejor;
        }

        // BUSQUEDA SECUENCIAL: devuelve el corredor con el menor Dorsal
        public static Corredor MenorDorsal(Corredor[] arreglo)
        {
            Corredor menor = arreglo[0];

            for (int i = 1; i < arreglo.Length; i++)
            {
                if (arreglo[i].Dorsal < menor.Dorsal)
                {
                    menor = arreglo[i];
                }
            }
            return menor;
        }
    }
}
