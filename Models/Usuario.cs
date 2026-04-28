namespace WebAPI_StockManager.Models
{
    public class Usuario
    {
        public int id_Usuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Contraseña { get; set; }
        public int id_Rol { get; set; }
    }
}