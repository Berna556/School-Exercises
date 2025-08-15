using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea12
{
    class Program
    {
        static void Main(string[] args)
        {
            double y, k1;
            double x = 7, paso = 1;

            y = 2;

            while (x < 10)
            {

                k1 = -Math.Sin(x) + (5 * y) * Math.Cos(x);

                y = y + (k1) * paso / 6;

                x = x + paso;

                Console.WriteLine(x);
            }

            Console.WriteLine("El valor de y cuando x es " + x + " es " + y);

            paso = 0.4;
            x = 7;

            while (x < 10)
            {

                k1 = -Math.Sin(x) + (5 * y) * Math.Cos(x);

                y = y + (k1) * paso / 6;

                x = x + paso;

                Console.WriteLine(x);
            }

            Console.WriteLine("El valor de y cuando x es " + x + " es " + y);

            paso = 0.2;
            x = 7;

            while (x < 10)
            {

                k1 = -Math.Sin(x) + (5 * y) * Math.Cos(x);

                y = y + (k1) * paso / 6;

                x = x + paso;

                Console.WriteLine(x);
            }

            Console.WriteLine("El valor de y cuando x es " + x + " es " + y);

            paso = 0.02;
            x = 7;

            while (x < 10)
            {

                k1 = -Math.Sin(x) + (5 * y) * Math.Cos(x);

                y = y + (k1) * paso / 6;

                x = x + paso;

                Console.WriteLine(x);
            }

            Console.WriteLine("El valor de y cuando x es " + x + " es " + y);

            paso = 0.002;
            x = 7;

            while (x < 10)
            {

                k1 = -Math.Sin(x) + (5 * y) * Math.Cos(x);

                y = y + (k1) * paso / 6;

                x = x + paso;

                Console.WriteLine(x);
            }

            Console.WriteLine("El valor de y cuando x es " + x + " es " + y);

            Console.ReadLine();
        }
    }
}
