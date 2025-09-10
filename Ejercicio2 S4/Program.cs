using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2_S4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random r = new Random();

            int NumeroGenerado = r.Next(1,6);


            switch (NumeroGenerado)
            {
                case 1:
                    Console.WriteLine("0 soles");
                    break;
                case 2:
                    Console.WriteLine("5 soles");
                    break;
                case 3:
                    Console.WriteLine("10 soles");
                    break;
                case 4:
                    Console.WriteLine("20 soles");
                    break;
                case 5:
                    Console.WriteLine("50 soles");
                    break;


                default: 
                    break;
            }


        }
    }
}
