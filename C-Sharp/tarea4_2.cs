using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tarea4
{
    class tarea4_2
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Insertar numero 1");
            int numero1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Insertar numero 2");
            int numero2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Insertar numero 3");
            int numero3 = int.Parse(Console.ReadLine());

            int patron1 = numero1 - numero2;
            int patron2 = numero2 - numero1;

            bool cambio = false;
            int nuevo_numero = 0;

            for (int i = 0; i <= 20; i++)
            {
                switch(i)
                {
                    case 0:
                        Console.WriteLine(numero1);
                        break;
                    case 1:
                        Console.WriteLine(numero2);
                        break;
                    case 2:
                        Console.WriteLine(numero3);
                        break;
                }

                if (i > 3)
                {
                    if (cambio == false)
                    {
                        if (i == 4)
                        {
                            nuevo_numero = numero3 + patron1;
                        }
                        else
                        {
                            nuevo_numero = nuevo_numero + patron1;
                        }
                        Console.WriteLine(nuevo_numero);
                        cambio = true;
                    }
                    else
                    {
                        nuevo_numero = nuevo_numero - patron2;
                        Console.WriteLine(nuevo_numero);
                        cambio = false;
                    }
                }
            }

            Console.ReadLine();
        }
    }
}
