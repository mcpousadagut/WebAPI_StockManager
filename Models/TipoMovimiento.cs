namespace WebAPI_StockManager.Models
{
    public class TipoMovimiento
    {
        public int id_TipoMovimiento { get; set; }
        public string Nombre { get; set; }
        public int AfectaStock { get; set; }
    }
}