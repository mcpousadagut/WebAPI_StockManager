using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Data
{
    public class ProductoData
    {

        public static bool Insertar(ProductoNuevoRequest nProducto)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("CrearProducto", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", nProducto.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nProducto.Descripcion);
                cmd.Parameters.AddWithValue("@Precio", nProducto.Precio);
                cmd.Parameters.AddWithValue("@Stock", nProducto.Stock);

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


        public static bool ModificarDatos(ProductoDatosRequest nProducto)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ModificarProducto", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Producto", nProducto.id_Producto);
                cmd.Parameters.AddWithValue("@Nombre", nProducto.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nProducto.Descripcion);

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

        public static bool ModificarPrecio(ProductoPrecioRequest nProducto)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ModificarPrecioProducto", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Producto", nProducto.id_Producto);
                cmd.Parameters.AddWithValue("@Precio", nProducto.Precio);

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

        public static bool CategorizarProducto(ProductoCategoriaRequest nProducto)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("CategorizarProducto", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Producto", nProducto.id_Producto);
                cmd.Parameters.AddWithValue("@id_Categoria", nProducto.id_Categoria);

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


        public static List<ProductoConsulta> ListarActivos()
        {
            List<ProductoConsulta> nListaProducto = new List<ProductoConsulta>();
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ListarProductosActivos", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    nConexion.Open();
                    //cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            nListaProducto.Add(new ProductoConsulta()
                            {
                                id_Producto = Convert.ToInt32(dr["id_Producto"]),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                                Precio = Convert.ToDecimal(dr["Precio"]),
                                Stock = Convert.ToInt32(dr["Stock"]),
                                NombreCategoria = dr["NombreCategoria"].ToString(),
                                Activo = Convert.ToBoolean(dr["Activo"])
                            });
                        }

                    }

                    return nListaProducto;
                }
                catch (Exception ex)
                {
                    return nListaProducto;
                }
            }
        }

        public static List<ProductoConsulta> ListarDesactivados()
        {
            List<ProductoConsulta> nListaProducto = new List<ProductoConsulta>();
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ListarDesactivados", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    nConexion.Open();
                    //cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            nListaProducto.Add(new ProductoConsulta()
                            {
                                id_Producto = Convert.ToInt32(dr["id_Producto"]),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                                Precio = Convert.ToDecimal(dr["Precio"]),
                                Stock = Convert.ToInt32(dr["Stock"]),
                                NombreCategoria = dr["NombreCategoria"].ToString(),
                                Activo = Convert.ToBoolean(dr["Activo"])
                            });
                        }

                    }

                    return nListaProducto;
                }
                catch (Exception ex)
                {
                    return nListaProducto;
                }
            }
        }

        public static ProductoConsulta ObtenerProducto(int id_Producto)
        {
            ProductoConsulta nProducto = new ProductoConsulta();
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ObtenerProducto", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Producto", id_Producto);

                try
                {
                    nConexion.Open();
                    //cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            nProducto = new ProductoConsulta()
                            {
                                id_Producto = Convert.ToInt32(dr["id_Producto"]),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                                Precio = Convert.ToDecimal(dr["Precio"]),
                                Stock = Convert.ToInt32(dr["Stock"]),
                                NombreCategoria = dr["NombreCategoria"].ToString(),
                                Activo = Convert.ToBoolean(dr["Activo"])
                            };
                        }
                    }

                    return nProducto;
                }
                catch (Exception ex)
                {
                    return nProducto;
                }
            }
        }

        public static bool DesactivarProducto(int id_Producto)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("DesactivaProducto", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Producto", id_Producto);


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

        public static bool ActivarProducto(int id_Producto)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ActivaProducto", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_Producto", id_Producto);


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