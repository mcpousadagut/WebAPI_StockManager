using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Data
{
    public class MovimientoInventarioData
    {
        public static bool InsertarMovimiento(MovimientoInventarioRequest nMovimientoInventario)
        {
            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("MovimientoStock", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_Producto", nMovimientoInventario.id_Producto);
                cmd.Parameters.AddWithValue("@id_Usuario", nMovimientoInventario.id_Usuario);
                cmd.Parameters.AddWithValue("@Cantidad", nMovimientoInventario.Cantidad);
                cmd.Parameters.AddWithValue("@id_TipoMovimiento", nMovimientoInventario.id_TipoMovimiento);

                nConexion.Open();
                cmd.ExecuteNonQuery();
                return true;

            }
        }


        public static List<MovimientoInventarioConsulta> ListarMovimientos()
        {
            List<MovimientoInventarioConsulta> nListaMovimientos = new List<MovimientoInventarioConsulta>();

            using (SqlConnection nConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("ListarMovimientos", nConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    nConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            nListaMovimientos.Add(new MovimientoInventarioConsulta()
                            {
                                id_Movimiento = Convert.ToInt32(dr["id_Movimiento"]),
                                Producto = dr["Producto"].ToString(),
                                Usuario = dr["Usuario"].ToString(),
                                TipoMovimiento = dr["TipoMovimiento"].ToString(),
                                Cantidad = Convert.ToInt32(dr["Cantidad"]),
                                Fecha_Movimiento = Convert.ToDateTime(dr["Fecha_movimiento"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return nListaMovimientos;
        }
    }
}