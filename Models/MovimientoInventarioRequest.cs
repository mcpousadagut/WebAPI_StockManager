namespace WebAPI_StockManager.Models
{
    public class MovimientoInventarioRequest
    {
        public int id_Producto { get; set; }
        public int id_Usuario { get; set; }
        public int Cantidad { get; set; }
        public int id_TipoMovimiento { get; set; }
    }
}