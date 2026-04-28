namespace WebAPI_StockManager.Models
{
    public class ProductoNuevoRequest
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

    }
}