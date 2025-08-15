using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace evidencia3
{
    class Program
    {
        static void Main(string[] args)
        {
            float gravedad = 9.81f;
            float vi = 15.0f;
            float distancia = 100.0f;
            float vf = vi + (gravedad * distancia);

            Console.WriteLine("Distancia: " + distancia + " | Velocidad final: " + vf);

            distancia = 150.0f;
            vf = vi + (gravedad * distancia);

            Console.WriteLine("Distancia: " + distancia + " | Velocidad final: " + vf);

            distancia = 250.0f;
            vf = vi + (gravedad * distancia);

            Console.WriteLine("Distancia: " + distancia + " | Velocidad final: " + vf);

            distancia = 300.0f;
            vf = vi + (gravedad * distancia);

            Console.WriteLine("Distancia: " + distancia + " | Velocidad final: " + vf);
            Console.ReadLine();
        }
    }
}
