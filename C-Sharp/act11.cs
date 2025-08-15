using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea9
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] x = new double[6];
            double[] y = new double[6];
            double[,] matriz = new double[6, 7];
            double pivote, factor;
            double x_0 = 0;
            double y_0 = 0;

            Console.WriteLine("Ingresar 6 valores de x: ");

            for (int i = 0; i < 6; i++)
            {
                double nueva_x = Convert.ToDouble(Console.ReadLine());
                x[i] = nueva_x;
            }

            Console.WriteLine("Ingresar 6 valores de y:");

            for (int i = 0; i < 6; i++)
            {
                double nueva_y = Convert.ToDouble(Console.ReadLine());
                y[i] = nueva_y;
            }

            Console.WriteLine("Valor del punto?:");
            x_0 = Convert.ToDouble(Console.ReadLine());

            for (int i = 0; i < 6; i = i + 1)
            {
                for (int j = 0; j < 6; j = j + 1)
                {
                    matriz[i, j] = Math.Pow(x[i], j);
                }
            }
            for (int i = 0; i < 6; i = i + 1)
            {
                matriz[i, 6] = y[i];
            }
            //Eliminación Gaussiana
            //------------------------------
            for (int reng = 0; reng < 6; reng = reng + 1)
            {
                pivote = matriz[reng, reng];
                for (int colu = 0; colu < 7; colu = colu + 1)
                {
                    matriz[reng, colu] = matriz[reng, colu] / pivote;
                }
                for (int reng_elimi = 0; reng_elimi < 6; reng_elimi = reng_elimi + 1)
                {
                    if (reng_elimi != reng)
                    {
                        factor = matriz[reng_elimi, reng];
                        for (int colu_elimi = 0; colu_elimi < 7; colu_elimi = colu_elimi + 1)
                        {
                            matriz[reng_elimi, colu_elimi] = matriz[reng_elimi, colu_elimi]
                                - factor * matriz[reng, colu_elimi];
                        }
                    }
                }
            }
            //------------------------------        
            for (int i = 0; i < 6; i = i + 1)
            {
                y_0 = y_0 + matriz[i, 6] * Math.Pow(x_0, i);
            }

            Console.WriteLine("El valor de y en " + x_0 + " es " + y_0);
            Console.ReadLine();
        }
    }
}
