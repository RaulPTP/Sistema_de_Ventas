using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_de_Ventas
{
    public class Producto_Carrito
    {

        public Producto Producto { get; set; }
        public int Cantidad { get; set; }

        public decimal Subtotal
        {

            get
            {
                if (Producto == null)
                {
                    return 0;
                }

                return Producto.PrecioProducto * Cantidad;
            }
        }

        public string NombreProducto

        {
            get
            {
                return Producto == null ? "" : Producto.NombreProducto;
            }
        }
    }
}
