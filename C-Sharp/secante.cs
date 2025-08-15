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
            double x_nueva, x_vieja, y_nueva, y_vieja, punto_medio, y_media, paso, variable_criterio;
            variable_criterio = 0.0000001;
            punto_medio = 0;
            x_vieja = 0;

            //Este es el punto de inicio
            x_nueva = -4;

            //Este es el tamaño de paso
            paso = 1;

            //Se evalúa la función antes de entrar al ciclo           
            y_nueva = (Math.Pow(x_nueva, 4)) - (2 * Math.Pow(x_nueva, 3)) - (5 * Math.Pow(x_nueva, 2)) + (12 * Math.Pow(x_nueva, 1)) - 5;
            y_vieja = y_nueva;

            //Mientras la y_nueva y la y_vieja tengan el mismo signo
            //sigue en el ciclo buscando
            while (y_nueva * y_vieja > 0)
            {
                x_vieja = x_nueva;
                x_nueva = x_vieja + paso;

                y_vieja = y_nueva;

                //Esta es la función a evaluar
                y_nueva = (Math.Pow(x_nueva, 4)) - (2 * Math.Pow(x_nueva, 3)) - (5 * Math.Pow(x_nueva, 2)) + (12 * Math.Pow(x_nueva, 1)) - 5;
            }

            if (y_nueva == 0)
            {
                Console.WriteLine("Ya se encontró la raiz en " + x_nueva);
            }

            while ((Math.Abs(y_nueva) > variable_criterio) & (Math.Abs(y_vieja)
                > variable_criterio))
            {
                punto_medio = x_vieja + (y_nueva * (x_vieja - x_nueva)
                    / (y_vieja - y_nueva));
                y_media = (Math.Pow(punto_medio, 4)) - (2 * Math.Pow(punto_medio, 3)) - (5 * Math.Pow(punto_medio, 2)) + (12 * Math.Pow(punto_medio, 1)) - 6;

                if (y_media * y_nueva > 0)
                {
                    x_nueva = punto_medio;
                    y_nueva = y_media;
                }
                else
                {
                    x_vieja = punto_medio;
                    y_vieja = y_media;
                }
            }

            Console.WriteLine("El intervalo en el que está la raíz está entre "
                + x_vieja + " y " + x_nueva);
            Console.WriteLine("El punto medio es: " + punto_medio);

            Console.ReadLine();
        }

    }
}
