using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act6
{
    class Program
    {
        static void Main(string[] args)
        {
            double[,] variable_matriz = new double[4, 4];
            double pivote, factor;

            for (int x = 0; x < 4; x++)
            {
                for (int y = 0; y < 4; y++)
                {
                    Console.WriteLine("Numero " + y + ":");
                    int numero = int.Parse(Console.ReadLine());

                    variable_matriz[x, y] = numero;
                }
            }

            for (int x = 0; x < 4; x++)
            {
                pivote = variable_matriz[x, x];

                for (int y = 0; y < 4; y++)
                {
                    variable_matriz[x, y] = variable_matriz[x, y] / pivote;
                }

                for (int x2 = 0; x2 < 4; x2++)
                {
                    if (x2 != x)
                    {
                        factor = variable_matriz[x2, x];

                        for (int y2 = 0; y2 < 4; y2++)
                        {
                            variable_matriz[x2, y2] = variable_matriz[x2, y2] - factor * variable_matriz[x, y2];
                        }
                    }
                }
            }

            for (int x = 0; x < 4; x++)
            {
                for (int y = 0; y < 4; y++)
                {
                    Console.Write(variable_matriz[x, y] + ",");
                }

                Console.WriteLine("\n");
            }

            Console.ReadKey();
        }
    }
}
