using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace evidencia1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Numero? (Mayor a cero y multiplo de tres)");
            int numero = int.Parse(Console.ReadLine());

            if (numero == 0)
            {
                Console.WriteLine("Error: Numero es cero");
                Console.ReadKey();
                System.Environment.Exit(1);
            }

            if (numero % 3 == 0)
            {
                while(numero <= 153)
                {
                    numero *= 3;
                    Console.WriteLine(numero);
                }

                int numero2 = numero - 153;

                Console.WriteLine(numero + "-" + numero2 + "=" + 153);
            }
            else
            {
                Console.WriteLine("Error: No es multiplo de 3");
            }

            Console.ReadKey();
        }
    }
}
