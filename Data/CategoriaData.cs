using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Data
{
    public class CategoriaData
    {
        public static bool Insertar(CategoriaRequest nCategoria)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("CrearCategoria", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", nCategoria.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nCategoria.Descripcion);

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


        public static bool ModificarCategoria(Categoria nCategoria)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ModificarCategoria", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Categoria", nCategoria.id_Categoria);
                cmd.Parameters.AddWithValue("@Nombre", nCategoria.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nCategoria.Descripcion);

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


        public static List<Categoria> Listar()
        {
            List<Categoria> nListaCategoria = new List<Categoria>();
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ListarCategorias", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    nConexion.Open();
                    //cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            nListaCategoria.Add(new Categoria()
                            {
                                id_Categoria = Convert.ToInt32(dr["id_Categoria"]),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                            });
                        }
                    }

                    return nListaCategoria;
                }
                catch (Exception ex)
                {
                    return nListaCategoria;
                }
            }
        }

        public static Categoria ObtenerCategoria(int id_Categoria)
        {
            Categoria nUsuario = new Categoria();
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ObtenerCategoria", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Categoria", id_Categoria);

                try
                {
                    nConexion.Open();
                    //cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            nUsuario = new Categoria()
                            {
                                id_Categoria = Convert.ToInt32(dr["id_Categoria"]),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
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

        public static bool EliminarCategoria(int id_Categoria)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("EliminarCategoria", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Categoria", id_Categoria);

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