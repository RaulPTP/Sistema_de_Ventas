
using Microsoft.Data.SqlClient;

/* 
 
 /|\
/ | \
  |
  |

 * Esta línea permite utilizar las herramientas que necesitamos para comunicarnos con SQL Server.
Por ejemplo, en nuestro código usamos estas dos herramientas:

SqlCommand: prepara y ejecuta una consulta SQL.
SqlDataReader: permite leer las filas que devuelve esa consulta.

Ambas pertenecen a Microsoft.Data.SqlClient.
*/


using System.Collections.Generic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

/*
 
 * Esta línea permite trabajar con colecciones genéricas, entre ellas List<T>.
Una lista es una estructura que permite almacenar varios elementos bajo una misma variable.

Por ejemplo, imagina que tienes estos productos:
- Producto 1: RD$100.
- Producto 2: RD$500.
- Producto 3: RD$250.

En lugar de crear una variable independiente para cada producto, podemos guardarlos en una lista.
 */


public class ProductoDatos   // <--- AQUI YA INIICIAMOS LA CLASE Y EL NUCLEO DE ESTE PROGRAMA COMO TAL
{
    Conexion conexion = new Conexion(); // AQUI HACEMOS UNA INSTANCA DONDE HAREMOS LA CONEXION
/*                          
                                
    Conexion: palabra reservada para la conexion con la base de datos

    conexion: el nombre que le vamos a poner

     y ya new conexion es  parte de c# para delcarar una nueva conexion*/ 


    // aqui enotnces tenemos el metodo de la clase el cual es:

    // Obtenernerproductos
    // y de por si es una lista porque no devolveremos un unico objeto/atributo, sino una lista de ellos 


    public List<Producto> ObtenerProductos()
    {

        // aqui es donde vamos a guardar los resultados

        List<Producto> productos = new List<Producto>();



        // esta es la consulta sql la cual s encarga de seleccionar y mostrar todos los productos
        // (osea realmente es una variable pero aja es una consulta y ya)

        string consulta = "SELECT * FROM Productos";



        // en esta parte de aqui ya juntamos lo que seria la consulta sql y la conexion
        // basicamente es una variable que usa "un tipo de dato especial SQL" 

        SqlCommand comando = new SqlCommand(consulta, conexion.conectar);



        // aqui ya solicitamos directamente lo que es la conexion de sql 

        conexion.conectar.Open();

        /*
        Veamos sus componentes:

        -  conexion: el objeto de nuestra clase Conexion.
        - .conectar: el campo que contiene el objeto SqlConnection.
        - .Open(): el método que abre la conexión.
        - ;: termina la instrucción.

        El punto(.) sirve para acceder a un miembro de un objeto o clase.Por eso escribimos conexion.conectar.Open(): 
        primero accedemos a conectar y luego llamamos a Open().
        */


        //------------------------------------------------------------------------------------------------------------------------



        // pues aqui hacemos una instancia la cual es la que nos permite leer los datos de la base de datos y guardarlos
        // en una variable para luego poder manipularlos

        SqlDataReader lector = comando.ExecuteReader();



        // luego tenemos este bucle el cual se encarga de leer los datos de la base de datos y guardarlos en la lista de productos  

        while (lector.Read())
        {
            // Aqui se crea un objeto de tipo producto como ya hicimos anteriormente en la clase Producto.cs
            // y se le asignan los valores de cada columna de la fila actual del lector.

            Producto producto = new Producto();


            // aqui como podemos ver se le da el atributo de objeto "producto" y entoncess de los datso leidos en "lector"
            // atrapa las columnas exactas de nuestra ase de datos

            // en este caso se convierte al tipo de dato correspondiente y de aquienglobado de los datos de lector
            // captura la columna correspondinte

            producto.IdProducto       = Convert.ToInt32(lector["id_producto"]);
            producto.NombreProducto   = lector["nombre_producto"].ToString();
            producto.PrecioProducto   = Convert.ToInt32(lector["precio_producto"]);
            producto.CantidadProducto = Convert.ToInt32(lector["Cantidad_Producto"]);


            // una vez de hace todo eso agrega a la listaproductos con ".Add" cada producto en si 

            productos.Add(producto);
        }

        // posterior a eso se cierra el lector y la conexion con la base de datos

        lector.Close();
        conexion.conectar.Close();


        // y justo despues retorna los valores que hemso conseguido en la lista productos

        return productos;
    }
}
