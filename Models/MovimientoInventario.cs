using System;

namespace WebAPI_StockManager.Models
{
    public class MovimientoInventario
    {
        public int id_Movimiento { get; set; }
        public int id_Producto { get; set; }
        public int id_Usuario { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha_Movimiento { get; set; }
        public int id_TipoMovimiento { get; set; }
    }
}