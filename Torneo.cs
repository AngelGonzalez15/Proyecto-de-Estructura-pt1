using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinal
{
    // =====================================================================
    //  TORNEO
    //  Crea los equipos, juega las carreras y muestra los resultados.
    // =====================================================================
    internal class Torneo
    {
        Random aleatorio = new Random();
        Equipo equipoA = new Equipo("Rayos");
        Equipo equipoB = new Equipo("Truenos");
        Corredor[] todos = new Corredor[8];   // los 8 corredores juntos
        
        // ---------------------------------------------------------------
        //  EJECUCION DEL TORNEO (unico metodo publico)
        // ---------------------------------------------------------------
        public void Jugar()
        {
            
            CrearEquipos();
            MostrarPuntos();
            JugarCarreras();
            ImprimirFinal();
            BuscarPorDorsal();
        }

        // Crea los corredores, arma las listas circulares y el arreglo de 8
        private void CrearEquipos()
        {
            equipoA.Corredores[0] = new Corredor(3, "Carlos");
            equipoA.Corredores[1] = new Corredor(5, "Luis");
            equipoA.Corredores[2] = new Corredor(7, "Ana");
            equipoA.Corredores[3] = new Corredor(2, "Maria");

            equipoB.Corredores[0] = new Corredor(4, "Pedro");
            equipoB.Corredores[1] = new Corredor(1, "Juan");
            equipoB.Corredores[2] = new Corredor(8, "Sofia");
            equipoB.Corredores[3] = new Corredor(6, "Miguel");

            equipoA.ArmarLista();
            equipoB.ArmarLista();

            for (int i = 0; i < 4; i++)
            {
                todos[i] = equipoA.Corredores[i];
                todos[i + 4] = equipoB.Corredores[i];
            }
        }

        // Muestra el total de puntos de cada equipo
        private void MostrarPuntos()
        {
            Console.WriteLine("PUNTOS -> " + equipoA.Nombre + ": " + equipoA.Puntos
                + " | " + equipoB.Nombre + ": " + equipoB.Puntos);
        }

        // El torneo termina cuando un equipo llega o supera los 30 puntos
        private bool TorneoTerminado()
        {
            return equipoA.Puntos >= 30 || equipoB.Puntos >= 30;
        }

        // ---------------------------------------------------------------
        //  CARRERAS DEL TORNEO: hasta 5 carreras
        // ---------------------------------------------------------------
        private void JugarCarreras()
        {
            for (int numero = 1; numero <= 5 && !TorneoTerminado(); numero++)
            {
                carrera(numero);

                // Si el torneo sigue, se reordenan los corredores al azar
                if (numero < 5 && !TorneoTerminado())
                {
                    equipoA.Reordenar(aleatorio);
                    equipoB.Reordenar(aleatorio);
                    Console.WriteLine("\nSe reordenan los corredores de cada equipo al azar");
                }
            }
        }

        // ---------------------------------------------------------------
        //  UNA CARRERA
        // ---------------------------------------------------------------
        private void carrera(int numero)
        {
            Console.WriteLine("\n========== CARRERA " + numero + " ==========");

            // Define que equipo sale primero
            Equipo primero = equipoA;
            Equipo segundo = equipoB;

            if (numero == 1)
            {
                primero = PrimerEquipoEnSalir();
                if (primero == equipoB)
                {
                    segundo = equipoA;
                }
            }

            // Cada equipo corre sus 4 tramos
            CorrerEquipo(primero);
            CorrerEquipo(segundo);

            // Se reparten los puntos
            AsignarPuntos(numero);

            // Se ordenan los corredores por tiempo y se muestran con los puntos
            MostrarOrdenados();
            MostrarPuntos();
        }

        // Primera carrera: sale primero el equipo del corredor con el menor dorsal
        // (busqueda secuencial)
        private Equipo PrimerEquipoEnSalir()
        {
            Corredor menor = Algoritmos.MenorDorsal(todos);
            Console.WriteLine("Menor dorsal: #" + menor.Dorsal + " " + menor.Nombre);

            if (equipoA.TieneCorredor(menor))
            {
                return equipoA;
            }
            return equipoB;
        }

        // Un equipo corre sus 4 tramos siguiendo el orden de su lista circular
        private void CorrerEquipo(Equipo equipo)
        {
            Console.WriteLine("\nSale el equipo " + equipo.Nombre);
            Console.Write("Orden del relevo: ");
            equipo.Lista.Imprimir();

            for (int i = 0; i < 4; i++)
            {
                Corredor corredor = equipo.Lista.Avanzar();   // corredor actual
                corredor.Tiempo = aleatorio.Next(9, 16);            // tiempo entre 9 y 15
                corredor.Penalidades = 0;
                Console.WriteLine("  Corre #" + corredor.Dorsal + " " + corredor.Nombre
                    + ": " + corredor.Tiempo + " s");

                // Los 3 primeros pasan el testigo al siguiente de la lista
                if (i < 3)
                {
                    if (aleatorio.Next(5) == 0)   // 1 de cada 5 pases falla
                    {
                        corredor.Tiempo = corredor.Tiempo + 2;
                        corredor.Penalidades = 2;
                        Console.WriteLine("  FALLO en el pase del testigo: +2 s, tiempo final de "
                            + corredor.Nombre + ": " + corredor.Tiempo + " s");
                    }
                    else
                    {
                        Console.WriteLine("  Pase del testigo correcto a " + corredor.Siguiente.Nombre);
                    }
                }
            }

            equipo.CalcularTotales();
            Console.WriteLine("  Tiempo total de " + equipo.Nombre + ": " + equipo.TiempoTotal
                + " s (penalidades: " + equipo.PenalidadesTotal + " s)");
        }


        // Devuelve el equipo ganador de la carrera: menor tiempo total;
        // si empatan, el de menos penalidades; si vuelven a empatar, null
        private Equipo GanadorDeCarrera()
        {
            if (equipoA.TiempoTotal < equipoB.TiempoTotal)
            {
                return equipoA;
            }
            if (equipoB.TiempoTotal < equipoA.TiempoTotal)
            {
                return equipoB;
            }
            if (equipoA.PenalidadesTotal < equipoB.PenalidadesTotal)
            {
                return equipoA;
            }
            if (equipoB.PenalidadesTotal < equipoA.PenalidadesTotal)
            {
                return equipoB;
            }
            return null;
        }


        // +10 puntos al equipo ganador y +5 al equipo del corredor mas rapido
        private void AsignarPuntos(int numero)
        {
            Console.WriteLine();

            // Ganador de la carrera
            Equipo ganador = GanadorDeCarrera();

            if (ganador != null)
            {
                ganador.SumarPuntos(10);
                Console.WriteLine("Ganador de la carrera " + numero + ": " + ganador.Nombre + " (+10 puntos)");
            }
            else
            {
                Console.WriteLine("Empate total: nadie suma los 10 puntos");
            }

            // Corredor mas rapido (busqueda secuencial)
            Corredor mejor = Algoritmos.MasRapido(todos);
            Equipo equipoMejor = equipoB;

            if (equipoA.TieneCorredor(mejor))
            {
                equipoMejor = equipoA;
            }

            equipoMejor.SumarPuntos(5);
            Console.WriteLine("Mejor corredor: #" + mejor.Dorsal + " " + mejor.Nombre
                + " (" + mejor.Tiempo + " s), +5 puntos para " + equipoMejor.Nombre);
        }

        // Ordena los 8 corredores por tiempo con QuickSort y los imprime
        private void MostrarOrdenados()
        {
            Algoritmos.QuickSort(todos, 0, todos.Length - 1);

            Console.WriteLine("\nCorredores ordenados por tiempo:");

            for (int i = 0; i < todos.Length; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". #" + todos[i].Dorsal + " " + todos[i].Nombre
                    + " - " + todos[i].Tiempo + " s");
            }
        }

        // ---------------------------------------------------------------
        //  FINAL DEL TORNEO
        // ---------------------------------------------------------------
        void ImprimirFinal()
        {
            Console.WriteLine("\n========== FIN DEL TORNEO ==========");

            if (equipoA.Puntos > equipoB.Puntos)
            {
                Console.WriteLine("Ganador del torneo: " + equipoA.Nombre);
            }
            else if (equipoB.Puntos > equipoA.Puntos)
            {
                Console.WriteLine("Ganador del torneo: " + equipoB.Nombre);
            }
            else
            {
                Console.WriteLine("El torneo termino en empate");
            }

            MostrarPuntos();

            // Anotaciones de cada equipo (se leen de su cola)
            Console.WriteLine("\nAnotaciones de " + equipoA.Nombre + ":");
            equipoA.Anotaciones.Imprimir();

            Console.WriteLine("Anotaciones de " + equipoB.Nombre + ":");
            equipoB.Anotaciones.Imprimir();
        }

        // ---------------------------------------------------------------
        //  BUSCAR UN CORREDOR POR DORSAL
        //  Primero se ordena por intercambio y luego se usa busqueda binaria
        // ---------------------------------------------------------------
        private void BuscarPorDorsal()
        {
            Algoritmos.OrdenarIntercambio(todos);

            Console.Write("\nEscriba el dorsal del corredor a buscar: ");
            int dorsal = int.Parse(Console.ReadLine());

            int posicion = Algoritmos.BusquedaBinaria(todos, dorsal, 0, todos.Length - 1);

            if (posicion == -1)
            {
                Console.WriteLine("No existe el dorsal " + dorsal);
            }
            else
            {
                Console.WriteLine("Encontrado: #" + todos[posicion].Dorsal + " " + todos[posicion].Nombre);
            }
        }
    }
}
