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
            double criterio, criterio_1, criterio_2;
            double yy_1, yy_2, yy_inicial;
            double x = 5, paso = 0.001;
            double x_final = 2, y_final = 7;

            //Valor propuesto
            yy_inicial = -10;

            yy_1 = yy_inicial;
            yy_2 = yy_inicial;

            //Runge-Kuta para inicializar los valores
            y = 1;
            yy = yy_inicial;
            x = 0;
            while (x < x_final)
            {

                yyy = -4 * yy  + Math.Sin(x);
                ky1 = paso * (-4 * yy + Math.Sin(x));
                k1 = paso * yy;
                ky2 = paso * (-4 * (yy + ky1 / 2)
                    + Math.Sin(x + paso / 2));
                k2 = paso * (yy + ky1 / 2);
                ky3 = paso * (-4 * (yy + ky2 / 2)
                    + Math.Sin(x + paso / 2));
                k3 = paso * (yy + ky2 / 2);
                ky4 = paso * (-4 * (yy + ky3) + Math.Sin(x + paso));
                k4 = paso * (yy + k3);
                y = y + (k1 + 2 * k2 + 2 * k3 + k4) / 6;
                yy = yy + (ky1 + 2 * ky2 + 2 * ky3 + ky4) / 6;
                x = x + paso;
            }

            criterio = y_final - y;

            criterio_2 = criterio;

            //Busqueda de el rango en donde está la raíz
            while (criterio * criterio_2 > 0)
            {

                yy_2 = yy_inicial;
                yy_inicial = yy_inicial + 1;

                criterio_2 = criterio;

                //Runge-Kutta
                y = 1;
                yy = yy_inicial;
                x = 0;
                while (x < x_final)
                {
                    yyy = -4 * yy + Math.Sin(x);
                    ky1 = paso * (-4 * yy + Math.Sin(x));
                    k1 = paso * yy;
                    ky2 = paso * (-4 * (yy + ky1 / 2)
                        + Math.Sin(x + paso / 2));
                    k2 = paso * (yy + ky1 / 2);
                    ky3 = paso * (-4 * (yy + ky2 / 2)
                        + Math.Sin(x + paso / 2));
                    k3 = paso * (yy + ky2 / 2);
                    ky4 = paso * (-4 * (yy + ky3) + Math.Sin(x + paso));
                    k4 = paso * (yy + k3);
                    y = y + (k1 + 2 * k2 + 2 * k3 + k4) / 6;
                    yy = yy + (ky1 + 2 * ky2 + 2 * ky3 + ky4) / 6;
                    x = x + paso;
                }
                criterio = y_final - y;
            }

            if (criterio == 0)
            {
                Console.WriteLine("El valor de la derivada en x=0 es " + yy);
            }

            yy_1 = yy_inicial;
            criterio_1 = criterio;

            //Método de bisección
            while (Math.Abs(criterio) > 0.00001)
            {

                yy_inicial = (yy_1 + yy_2) / 2;

                //Runge-Kutta
                y = 1;
                yy = yy_inicial;
                x = 0;
                while (x < x_final)
                {
                    yyy = -4 * yy + Math.Sin(x);
                    ky1 = paso * (-4 * yy + Math.Sin(x));
                    k1 = paso * yy;
                    ky2 = paso * (-4 * (yy + ky1 / 2)
                        + Math.Sin(x + paso / 2));
                    k2 = paso * (yy + ky1 / 2);
                    ky3 = paso * (-4 * (yy + ky2 / 2)
                        + Math.Sin(x + paso / 2));
                    k3 = paso * (yy + ky2 / 2);
                    ky4 = paso * (-4 * (yy + ky3) + Math.Sin(x + paso));
                    k4 = paso * (yy + k3);
                    y = y + (k1 + 2 * k2 + 2 * k3 + k4) / 6;
                    yy = yy + (ky1 + 2 * ky2 + 2 * ky3 + ky4) / 6;
                    x = x + paso;
                }

                criterio = y_final - y;

                if (criterio * criterio_2 < 0)
                {
                    yy_1 = yy_inicial;
                    criterio_1 = criterio;
                }
                else
                {
                    yy_2 = yy_inicial;
                    criterio_2 = criterio;
                }

            }

            Console.WriteLine("El valor de la derivada en el inicio es de " + yy_inicial);

            Console.ReadLine();
        }
    }
}
