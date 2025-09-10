using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMC_S4_Clase2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //ENTRADA

            float peso, altura,IMC;

            Console.WriteLine("Ingrese su peso: ");
            peso = float.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese su altura: ");
            altura = float.Parse(Console.ReadLine());

            //PROCESO

            //IMC = peso / (altura * altura);
            IMC = peso / (float) Math.Pow(altura, 2);


            //SALIDA
            if (IMC > 30) 
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("Obeso");
            }
            else if (IMC >=25)

            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Sobrepeso");
            }
            else if (IMC >=18.5)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Normal");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Bajo");
            }


            Console.WriteLine("Tu IMC es: "+IMC);

            Console.ReadKey();
        }
    }
}
