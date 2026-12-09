
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

public class ProductoDatos
{
    Conexion conexion = new Conexion();

    public List<Producto> ObtenerProductos()
    {
        List<Producto> productos = new List<Producto>();

        string consulta = @"
            SELECT
                P.id_producto,
                P.nombre_producto,
                P.precio_producto,
                P.Cantidad_Producto,
                C.nombre_categoria AS categoria
            FROM Productos P
            INNER JOIN Categorias C
                ON P.id_categoria = C.id_categoria

            UNION ALL

            SELECT
                P.id_producto,
                P.nombre_producto,
                P.precio_producto,
                P.Cantidad_Producto,
                'General' AS categoria
            FROM Productos_General PG
            INNER JOIN Productos P
                ON PG.id_producto = P.id_producto;
        ";

        try
        {
            conexion.conectar.Open();

            using (SqlCommand comando = new SqlCommand(consulta, conexion.conectar))
            using (SqlDataReader lector = comando.ExecuteReader())
            {
                while (lector.Read())
                {
                    Producto producto = new Producto();

                    producto.IdProducto = Convert.ToInt32(lector["id_producto"]);
                    producto.NombreProducto = lector["nombre_producto"].ToString();
                    producto.PrecioProducto = Convert.ToDecimal(lector["precio_producto"]);
                    producto.CantidadProducto = Convert.ToInt32(lector["Cantidad_Producto"]);
                    producto.CategoriaProducto = lector["categoria"].ToString();

                    productos.Add(producto);
                }
            }
        }
        finally
        {
            if (conexion.conectar.State == ConnectionState.Open)
            {
                conexion.conectar.Close();
            }
        }

        return productos;
    }
}
