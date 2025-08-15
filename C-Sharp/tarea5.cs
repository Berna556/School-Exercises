using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tamano de la matriz?");
            int tamano = int.Parse(Console.ReadLine());
            bool invalido = false;

            double[,] variable_matriz = new double[tamano, tamano];
            double pivote, factor;

            for (int x = 0; x < tamano; x++)
            {
                for (int y = 0; y < tamano; y++)
                {
                    Console.WriteLine("Numero " + y + ":");
                    int numero = int.Parse(Console.ReadLine());

                    variable_matriz[x, y] = numero;
                }
            }

            for (int x = 0; x < tamano; x++)
            {
                pivote = variable_matriz[x, x];

                for (int y = 0; y < tamano; y++)
                {
                    variable_matriz[x, y] = variable_matriz[x, y] / pivote;
                }

                if (invalido == false)
                {
                    for (int x2 = 0; x2 < tamano; x2++)
                    {
                        if (x2 != x)
                        {
                            factor = variable_matriz[x2, x];

                            for (int y2 = 0; y2 < tamano; y2++)
                            {
                                variable_matriz[x2, y2] = variable_matriz[x2, y2] - factor * variable_matriz[x, y2];

                                if (Double.IsNaN(variable_matriz[x2, y2]))
                                {
                                    invalido = true;
                                }
                            }
                        }
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Sistema incompatible");
                    Console.ReadKey();
                    System.Environment.Exit(1);
                }
            }

            for (int x = 0; x < tamano; x++)
            {
                for (int y = 0; y < tamano; y++)
                {
                    Console.Write(variable_matriz[x, y] + ",");
                }

                Console.WriteLine("\n");
            }

            Console.WriteLine("Ecuaciones dependientes");

            Console.ReadKey();
        }
    }
}
