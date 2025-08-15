using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea3
{
    class tarea3_1
    {
        static void Main(string[] args)
        {
            Console.Write("Cuantas filas tiene la matriz:");
            string linea = Console.ReadLine();
            int filas = int.Parse(linea);
            int[][] matriz = new int[filas][];

            for (int i = 0; i < matriz.Length; i++)
            {
                Console.Write("Cuantas columnas tiene la fila " + i + ":");
                linea = Console.ReadLine();
                int elementos = int.Parse(linea);
                matriz[i] = new int[elementos];

                for (int g = 0; g < matriz[i].Length; g++)
                {
                    Console.Write("Ingresar numero:");
                    linea = Console.ReadLine();
                    matriz[i][g] = int.Parse(linea);
                }
            }

            for (int i = 0; i < matriz.Length; i++)
            {
                for (int g = 0; g < matriz[i].Length; g++)
                {
                    Console.Write(matriz[i][g] + " ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
