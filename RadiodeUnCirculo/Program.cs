using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RadiodeUnCirculo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Radio de un Circulo");
            Console.WriteLine("Ingresar el radio de un circulo; ");
            double r = Convert.ToDouble(Console.ReadLine());
            double a = Math.PI * Math.Pow(r,2);
            Console.WriteLine("Su Area es; " + a);
        }
    }
}
