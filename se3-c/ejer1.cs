using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace se3_c
{
    internal class ejer1
    {
        static void Main(string[] args)
        {
            string nombre;
            string carrera;

            Console.Write("Ingresa tu nombre: ");
            nombre = Console.ReadLine();
            Console.Clear();

            Console.Write("Ingresa tu carrera: ");
            carrera = Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Bienvenido {0}, así que tu carrera es {1}, que baboso jasdasda.", nombre, carrera);

            Console.ReadKey();
        }
    }
}
