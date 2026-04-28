using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Data
{
    public class UsuarioData
    {
        public static bool Insertar(UsuarioRequest nUsuario)
        {
            nUsuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(nUsuario.Contraseña);


            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("CrearUsuario", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = nUsuario.Nombre;
                cmd.Parameters.Add("@Apellido", SqlDbType.NVarChar, 50).Value = nUsuario.Apellido;
                cmd.Parameters.Add("@Contraseña", SqlDbType.NVarChar, 255).Value = nUsuario.Contraseña;
                cmd.Parameters.AddWithValue("@id_Rol", SqlDbType.Int).Value = 2;

                try
                {
                    nConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al Insertar Nuevo Usuario: " + ex.Message);
                    return false;
                }
            }
        }


        public static bool ModificarDatos(UsuarioDatosRequest nUsuario)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ModificarDatosUsuario", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Usuario", nUsuario.id_Usuario);
                cmd.Parameters.AddWithValue("@Nombre", nUsuario.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", nUsuario.Apellido);

                try
                {
                    nConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public static bool ModificarContraseña(UsuarioContraseñaRequest nUsuario)
        {
            nUsuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(nUsuario.Contraseña);

            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ModificarContraseña", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@id_Usuario", SqlDbType.Int).Value = nUsuario.id_Usuario;
                cmd.Parameters.Add("@Contraseña", SqlDbType.NVarChar, 255).Value = nUsuario.Contraseña;

                try
                {
                    nConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("Error al modificar la contraseña del usuario: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool ResetearContraseña(RestablecerContraseñaRequest nUsuario)
        {
            nUsuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(nUsuario.Contraseña);

            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("RestablecerContraseña", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 50).Value = nUsuario.Nombre;
                cmd.Parameters.Add("@Apellido", SqlDbType.NVarChar, 50).Value = nUsuario.Apellido;
                cmd.Parameters.Add("@Contraseña", SqlDbType.NVarChar, 255).Value = nUsuario.Contraseña;

                try
                {
                    nConexion.Open();
                    var resultado = cmd.ExecuteScalar();
                    return resultado != null && Convert.ToInt32(resultado) == 1;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("Error al resetear contraseña: " + ex.Message);
                    return false;
                }
            }
        }

        public static bool ModificarRol(UsuarioRolRequest nUsuario)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ModificarRolUsuario", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Usuario", nUsuario.id_Usuario);
                cmd.Parameters.AddWithValue("@id_Rol", nUsuario.id_Rol);

                try
                {
                    nConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public static List<Usuario> Listar()
        {
            List<Usuario> nListaUsuario = new List<Usuario>();
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ListarUsuarios", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    nConexion.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            nListaUsuario.Add(new Usuario()
                            {
                                id_Usuario = Convert.ToInt32(dr["id_Usuario"]),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Contraseña = dr["Contraseña"].ToString(),
                                id_Rol = Convert.ToInt32(dr["id_Rol"]),
                            });
                        }

                    }

                    return nListaUsuario;
                }
                catch (Exception ex)
                {
                    return nListaUsuario;
                }
            }
        }

        public static Usuario ObtenerUsuario(int id_Usuario)
        {
            Usuario nUsuario = new Usuario();
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ObtenerUsuario", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Usuario", id_Usuario);

                try
                {
                    nConexion.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            nUsuario = new Usuario()
                            {
                                id_Usuario = Convert.ToInt32(dr["id_Usuario"]),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Contraseña = dr["Contraseña"].ToString(),
                                id_Rol = Convert.ToInt32(dr["id_Rol"]),
                            };
                        }
                    }

                    return nUsuario;
                }
                catch (Exception ex)
                {
                    return nUsuario;
                }
            }
        }

        public static bool EliminarUsuario(int id_Usuario)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("EliminarUsuario", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Usuario", id_Usuario);

                try
                {
                    nConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
    }
}