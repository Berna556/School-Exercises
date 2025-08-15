using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea4
{
    class tarea4_1
    {
        static void Main(string[] args)
        {
            int que_numero = 0;

            for (int i = 0; i <= 1000; i++)
            {
                int numero = (i^3)-(500*i)+200;
                Console.WriteLine(numero);

                if (numero > 0)
                {
                    que_numero = i;
                }
            }

            Console.WriteLine("Hay un cambio de signo en el termino " + que_numero);

            Console.ReadLine();
        }
    }
}
