using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DolaresAPesos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dolares a Pesos");
            Console.WriteLine("Ingrese la cantidad de Dolares; ");
            double D = Convert.ToDouble(Console.ReadLine());
            double P = D * 1356.59;
            Console.WriteLine("Los Dolares en peso es; "+ P);
        }
    }
}
