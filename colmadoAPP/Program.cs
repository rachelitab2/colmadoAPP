using System;
using colmadoAPP;

namespace ColmadoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Equipos de LIDOM");
            string[] equipos = { "Tigres del Licey", 
                "Leones del Escogido", 
                "Aguilas Cibaeñas", 
                "Toros del Este", 
                "Gigantes del Cibao", 
                "Estrellas Orientales" };

            Console.WriteLine("Los 6 Equipos de LIDOM son: \n");
            foreach (string equip in equipos)
            {
                Console.WriteLine($"***{equip}");
            }
            Console.ReadKey();
        }
    }

}