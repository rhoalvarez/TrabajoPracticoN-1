using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperaturaenGradosCelsius
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Temperatura en Grados Fahrenheit");
            Console.WriteLine("Ingrese la temperatura en grados Celsius; ");
            double c = Convert.ToDouble(Console.ReadLine());
            double f = (c * 9 / 5) + 32;
            Console.WriteLine("La temperatura en grados fahrenheit es; "+ f);
        }
    }
}
