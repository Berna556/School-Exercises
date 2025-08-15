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
            double[,] variable_matriz = {{3,6,7,2,10,1,3},
                                        {10,20,36,24,80,42,64},
                                        {65,32,10,90,32,4,5},
                                        {50,4,3,2,92,8,6},
                                        {69,54,32,23,40,10,30},
                                        {32,61,72,20,14,12,30},
                                        {37,68,79,20,10,11,33},};
            double pivote, factor;

            bool invalido = false;

            for (int x = 0; x < 7; x++)
            {
                pivote = variable_matriz[x, x];

                for (int y = 0; y < 7; y++)
                {
                    variable_matriz[x, y] = variable_matriz[x, y] / pivote;
                }

                if (invalido == false)
                {
                    for (int x2 = 0; x2 < 7; x2++)
                    {
                        if (x2 != x)
                        {
                            factor = variable_matriz[x2, x];

                            for (int y2 = 0; y2 < 7; y2++)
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
                    Console.WriteLine("La matriz no tiene solucion");
                    Console.ReadKey();
                    System.Environment.Exit(1);
                }
            }

            for (int x = 0; x < 7; x++)
            {
                for (int y = 0; y < 7; y++)
                {
                    Console.Write(variable_matriz[x, y] + ",");
                }

                Console.WriteLine("\n");
            }

            Console.ReadKey();
        }
    }
}
