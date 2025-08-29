using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LongitudDeUnLado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Longitud de un Cubo");
            Console.WriteLine("Ingrese la longitud de un lado; ");
            double lado = Convert.ToDouble(Console.ReadLine());
            double v = Math.Pow(lado, 3); 
            Console.WriteLine("El volumen  es; "+ v);
            

          
        }
    }
}
