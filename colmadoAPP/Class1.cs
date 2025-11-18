using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ColmadoApp;

namespace colmadoAPP
{
    public class Producto
    {
        public string Nombre;
        public decimal Precio;
        public int CantidadStock;
        public string categoria;

        public Producto(string nombre, decimal precio, int Stock, string categoria)
        {
            Nombre = nombre;
            Precio = precio;
            CantidadStock = Stock;
            this.categoria = categoria;
        }
        public void MostrarInfo()
        {
            Console.WriteLine($"Producto: {Nombre}");
            Console.WriteLine($"Precio: RD$ {Precio:C}");
            Console.WriteLine($"Stock: {CantidadStock}");
            Console.WriteLine($"Categoría: {categoria}");
        }
        public bool Vender(int cantidad)
        {
            if (CantidadStock >= cantidad)
            {
                CantidadStock -= cantidad;
                return true;
            }
            else
            {
                Console.WriteLine("No hay suficiente stock para completar la venta.");
                return false;
            }
        }

    }
}
