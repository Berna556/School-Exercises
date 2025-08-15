using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea11
{
    class Program
    {
        static void Main(string[] args)
        {
            double base_rectangulo, altura_1, altura_2, altura_total, valor, x;
            double partes = 0, area = 0;
            double lim_inferior = 3, lim_superior = 7;

            Console.WriteLine("Limite infeior?");
            lim_inferior = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Limite superior?");
            lim_superior = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Cuantas partes?");
            partes = Convert.ToDouble(Console.ReadLine());

            base_rectangulo = (lim_superior - lim_inferior) / partes;

            x = lim_inferior;

            while (x < lim_superior)
            {
                valor = Math.Pow(x, -2);
                altura_1 = Math.Pow(Math.E, valor);
                x = x + base_rectangulo;
                altura_2 = Math.Pow(Math.E, valor);
                altura_total = (altura_1 + altura_2) / 2;

                area = area + (base_rectangulo * altura_total) / 2;

            }
            Console.WriteLine("El valor del area es " + area);
            Console.ReadLine();
        }
    }
}
