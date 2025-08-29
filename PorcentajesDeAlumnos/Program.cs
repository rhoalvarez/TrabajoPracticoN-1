using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PorcentajesDeAlumnos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Porcentajes De Alumnos");
            Console.WriteLine("Ingresar cantidad total de alumnos: ");
            double totalalumnos = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingresar Cantidad de alumnos aprobados: ");
            double alumnosaprobados = Convert.ToDouble(Console.ReadLine());
            double PA = (alumnosaprobados * 100) / totalalumnos;
            Console.WriteLine(" El porcentaje de alumnos aprobados es ;  %"+ PA);

        }
    }
}
