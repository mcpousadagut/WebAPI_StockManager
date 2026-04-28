using System;
using System.Data;
using System.Data.SqlClient;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Data
{
    public class UsuarioLoginData
    {
        public UsuarioLogin LoginUsuario(string Nombre)
        {
            UsuarioLogin Usuario = null;

            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("LoginUsuario", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = Nombre;

                nConexion.Open();

                using (SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    if (reader.Read())
                    {
                        Usuario = new UsuarioLogin
                        {
                            id_Usuario = Convert.ToInt32(reader["id_Usuario"]),
                            Nombre = reader["Nombre"]?.ToString(),
                            Contraseña = reader["Contraseña"]?.ToString(),
                            Rol = reader["Rol"]?.ToString().Trim()
                        };
                    }
                }
            }
            return Usuario;
        }
    }
}