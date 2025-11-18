using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace colmadoAPP
{
    public class ProductoMejorado
    {
        public string Nombre;
        public decimal Precio;
        public int Stock;
        public CategoriaProducto Categoria;

    

        public ProductoMejorado(string nombre, decimal precio, int stock, CategoriaProducto categoria)
        {
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
            Categoria = categoria;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"{ Nombre} - RD${Precio:N2}");
            Console.WriteLine($"Categoria : {Categoria}");

        }
    }
}


