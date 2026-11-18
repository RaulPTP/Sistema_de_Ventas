
using Microsoft.Data.SqlClient;

public class Conexion
{
    public SqlConnection conectar = new SqlConnection(
        "Data Source=Olympus;Initial Catalog=Sistema_de_Ventas;Integrated Security=True;TrustServerCertificate=True"
    );
}
