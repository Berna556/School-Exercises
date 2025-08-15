using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act4
{
    class act4_3
    {
        static void Main(string[] args)
        {
            for (int i = 2; i < 1000; i++)
            {
                int esPrimo = 0;

                for (int g = 1; g < i; g++)
                {
                    if (i % g == 0)
                        esPrimo++;

                    if (esPrimo == 2) break;
                }
                if (esPrimo != 2)
                    Console.WriteLine(i);

                esPrimo = 0;
            }
            Console.ReadKey();
        }
    }
}
