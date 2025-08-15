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
            Console.WriteLine("Tamano de la matriz?");
            int tamano = int.Parse(Console.ReadLine());

            if (tamano > 16)
                Console.WriteLine("Error: Matriz muy grande");

            int[] valores = new int[tamano];

            for (int i = 0; i < tamano; i++)
            {
                Console.WriteLine("Valor? (Entre 200 y 600)");
                int valor = int.Parse(Console.ReadLine());

                if ((valor >= 200) && (valor <= 600))
                {
                    valores[i] = valor;
                }
                else
                {
                    Console.WriteLine("Error: Fuera de los limites");
                }
            }

            Console.WriteLine("");

            for (int i = 0; i < tamano; i++)
            {
                if (valores[i] % 2 == 0)
                {
                    Console.WriteLine(valores[i] / 2); 
                }
                else
                {
                    Console.WriteLine((valores[i] * 3) + 1);
                }
            }

            Console.ReadKey();
        }
    }
}
