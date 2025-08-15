using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen_final
{
    class Program
    {
        static void Main(string[] args)
        {
            float[] x = new float[5];
            float[] scraps = new float[5];
            float[,] matriz = new float[5, 6];
            float[] l = new float[5];
            float pivote, factor;
            float x_0 = 5;
            float y_0 = 0;

            for (int i = 0; i < 5; i++)
            {
                switch(i)
                {
                    case 0:
                        Console.WriteLine("Mes de Enero?");
                        break;
                    case 1:
                        Console.WriteLine("Mes de Febrero?");
                        break;
                    case 2:
                        Console.WriteLine("Mes de Marzo?");
                        break;
                    case 3:
                        Console.WriteLine("Mes de Abril?");
                        break;
                    case 4:
                        Console.WriteLine("Mes de Mayo?");
                        break;
                }

                x[i] = i;

                float scrap = float.Parse(Console.ReadLine());
                scraps[i] = scrap;
            }

            float promedio = (scraps[0] + scraps[1] + scraps[2] + scraps[3] + scraps[4])/5;
            float junio = promedio + scraps[4];

            Console.WriteLine("Mi propuesta:");
            Console.WriteLine("Junio: " + junio);

            //Interpolacion
            for (int i = 0; i < 5; i++)
            {
                l[i] = 1;
                for (int j = 0; j < 5; j++)
                {
                    if (i != j)
                    {
                        l[i] = l[i] * (x_0 - x[j]) / (x[i] - x[j]);
                    }
                }
                y_0 = y_0 + l[i] * scraps[i];
            }
            Console.WriteLine("\nInterpolacion: ");
            Console.WriteLine("El valor de y en " + x_0 + " es " + y_0);

            //Gauss Jordan
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matriz[i, j] = (float)Math.Pow(x[i], j);
                }
            }
            for (int i = 0; i < 5; i++)
            {
                matriz[i, 5] = scraps[i];
            }

            for (int reng = 0; reng < 5; reng++)
            {
                pivote = matriz[reng, reng];
                for (int colu = 0; colu < 6; colu++)
                {
                    matriz[reng, colu] = matriz[reng, colu] / pivote;
                }
                for (int reng_elimi = 0; reng_elimi < 5; reng_elimi++)
                {
                    if (reng_elimi != reng)
                    {
                        factor = matriz[reng_elimi, reng];
                        for (int colu_elimi = 0; colu_elimi < 6; colu_elimi++)
                        {
                            matriz[reng_elimi, colu_elimi] = matriz[reng_elimi, colu_elimi] - factor * matriz[reng, colu_elimi];
                        }
                    }
                }
            }

            for (int i = 0; i < 5; i++)
            {
                y_0 = y_0 + matriz[i, 5]*(float)Math.Pow(x_0, i);
            }
            Console.WriteLine("\nGauss Jordan: ");
            Console.WriteLine("El valor de y en " + x_0 + " es " + y_0);

            Console.ReadLine();
        }
    }
}
