using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TasadeInteres
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tasa de Intreres");
            Console.WriteLine("Ingrese el monto principal; ");
            double P= Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la tasa de interes anual (%); ");
            double R = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese el tiempo (Años); ");
            double T = Convert.ToDouble(Console.ReadLine());
            double I = P * R * T / 100;
            Console.WriteLine("EL Interes es; " + I);

        }
    }
}
