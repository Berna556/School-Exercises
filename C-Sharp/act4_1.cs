using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act4
{
    class act4_1
    {
        static void Main(string[] args)
        {
            int[] numeros = new int[100];
            int numero = 1;
            int posicion = 0;

            while(numero != 0)
            {
                Console.WriteLine("Ingresa un numero menor a 50");
                numero = int.Parse(Console.ReadLine());

                if (numero > 50)
                {
                    Console.WriteLine("Error: numero muy grande");
                }

                numeros[posicion] = numero;
                posicion++;
            }

            Console.Clear();

            for (int i = 0; i < posicion-1; i++)
            {
                Console.WriteLine(numeros[i]);
            }

            Console.WriteLine("Maximo: " + numeros.Max());
            Console.WriteLine("Promedio: " + numeros.Average());

            Console.ReadLine();
        }
    }
}
