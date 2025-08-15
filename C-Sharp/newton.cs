using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act7
{
    class Program
    {
        static void Main(string[] args)
        {
            double x, y, dy, variable_criterio;

            variable_criterio = 0.001;

            x = -4;

            y = (Math.Pow(x, 4)) - (2 * Math.Pow(x, 3)) - (5 * Math.Pow(x, 2)) + (12 * Math.Pow(x, 1)) - 5;


            while (Math.Abs(y) > variable_criterio)
            {
                y = (Math.Pow(x, 4)) - (2 * Math.Pow(x, 3)) - (5 * Math.Pow(x, 2)) + (12 * Math.Pow(x, 1)) - 5;
                dy = (Math.Pow(x, 3)) - (6 * Math.Pow(x, 2)) - (10 * Math.Pow(x, 1)) + 12;

                x = x - (y / dy);
            }
            Console.WriteLine("La x final es: " + x);
            Console.WriteLine("La y final es: " + y);

            Console.ReadLine();
        }

    }
}
