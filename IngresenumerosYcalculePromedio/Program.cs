using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IngresenumerosYcalculePromedio
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Console.WriteLine("Calcular Promedio");
            Console.WriteLine("Ingrese 1 Numero; ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese 2 Numero; ");
            double  num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese 3 Numero; ");
            double num3 = Convert.ToDouble(Console.ReadLine());
            double P = (num1 + num2 + num3) / 3;
            Console.WriteLine("Su promedio es; "+ P);


        }
    }
}
