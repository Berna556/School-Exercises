using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea3
{
    class act3_2
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cantidad de materias?");
            int cantidad = int.Parse(Console.ReadLine());

            int[] calificaciones = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("Calificacion?");
                int calificacion = int.Parse(Console.ReadLine());

                calificaciones[i] = calificacion;
            }

            Console.Write("Promedio: " + calificaciones.Average());
            Console.Write("\nCalificacion mas baja: " + calificaciones.Min());
            Console.Write("\nCalificacion mas alta: " + calificaciones.Max());

            Console.ReadLine();
        }
    }
}
