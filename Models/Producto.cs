namespace WebAPI_StockManager.Models
{
    public class Producto
    {
        public int id_Producto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Activo { get; set; }
        public int id_Categoria { get; set; }
    }
}