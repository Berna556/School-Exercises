using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace actividad15
{
    class Program
    {
        static void Main(string[] args)
        {
            double y, yy, yyy, k1, k2, k3, k4, ky1, ky2, ky3, ky4;
            double x = -1, paso = 0.01;

            y = -6;

            yy = 1;

            while (x < 2)
            {

                yyy = -4 * yy  + Math.Sin(x);

                ky1 = paso * (-4 * yy + Math.Sin(x));
                k1 = paso * yy;

                ky2 = paso * (-4 * (yy + ky1 / 2)  * (y + k1 / 2)
                    + Math.Sin(x + paso / 2));
                k2 = paso * (yy + ky1 / 2);

                ky3 = paso * (-4 * (yy + ky2 / 2) * (y + k2 / 2)
                    + Math.Sin(x + paso / 2));
                k3 = paso * (yy + ky2 / 2);

                ky4 = paso * (-4 * (yy + ky3) * (y + k3) + Math.Sin(x + paso));
                k4 = paso * (yy + k3);

                y = y + (k1 + 2 * k2 + 2 * k3 + k4) / 6;
                yy = yy + (ky1 + 2 * ky2 + 2 * ky3 + ky4) / 6;

                x = x + paso;

            }
            Console.WriteLine("El valor de y cuando x es " + x + " es " + y);

            Console.ReadLine();
        }
    }
}
