using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act4
{
    class act4_2
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 30; i++)
            {
                Console.WriteLine(((i ^ 2) - 2) / i);
            }

            Console.ReadLine();
        }
    }
}
