using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea3
{
    class Program
    {
        static void Main(string[] args)
        {
            string[,] valores = new string[3,3];

            Console.WriteLine("Cuantas escuelas fuiste?");
            int escuelas = int.Parse(Console.ReadLine());

            Console.WriteLine("Cuantos maestros tuviste?");
            int maestros = int.Parse(Console.ReadLine());

            for (int i = 0; i < escuelas; i++)
            {
                for (int g = 0; g < maestros; g++)
                {
                    Console.WriteLine("Nombre del maestro?");
                    string maestro = Console.ReadLine();

                    valores[g,i] = maestro;
                }
            }
        }
    }
}
