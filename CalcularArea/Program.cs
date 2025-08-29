using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcularArea
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calcule el area");
            Console.WriteLine("Ingrese la base: ");
            double base1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la altura; ");
            double altura1 = Convert.ToDouble(Console.ReadLine());
            double area = base1 * altura1 / 2;
            Console.WriteLine("El ares es: " + area); 
         

        }
    }
}
