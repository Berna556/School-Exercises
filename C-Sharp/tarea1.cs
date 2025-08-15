using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example1
{
    class Program
    {
        public static bool contrante_1;
        public static bool contrante_2;
        public static bool contrante_3;
        static void Main(string[] args)
        {
            int numero_1, numero_2, numero_3;
            Console.WriteLine("Insertar numero 1: ");
            numero_1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Insertar numero 2: ");
            numero_2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Insertar numero 3: ");
            numero_3 = Convert.ToInt32(Console.ReadLine());

            int opera_1 = numero_1 + numero_2 - numero_3;
            int opera_2 = numero_1 * numero_2 * numero_3;
            decimal opera_3 = Decimal.Remainder(numero_2, numero_3);

            Console.WriteLine("\nopera_1 = " +  opera_1);
            Console.WriteLine("opera_2 = " + opera_2);
            Console.WriteLine("opera_3 = " + opera_3);

            if (numero_1 == numero_3)
            {
                contrante_1 = true;
            }

            if (numero_1 > numero_2)
            {
                contrante_2 = true;
            }

            if (contrante_1 == true && contrante_2 == true)
            {
                contrante_3 = true;
            }

            Console.WriteLine("\ncontrante_1 = " + contrante_1);
            Console.WriteLine("contrante_2 = " + contrante_2);
            Console.WriteLine("contrante_3 = " + contrante_3);

            Console.ReadKey();
        }
    }
}
