using System.Configuration;

namespace WebAPI_StockManager.Data
{
    public class Conexion
    {
        //Conexión a BBDD portable desde web.config
        public static string rutaConexion = ConfigurationManager.ConnectionStrings["StockManagerDB"].ConnectionString;
    }
}