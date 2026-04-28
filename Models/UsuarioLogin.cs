namespace WebAPI_StockManager.Models
{
    public class UsuarioLogin
    {
        public int id_Usuario { get; set; }
        public string Nombre { get; set; }
        public string Contraseña { get; set; }
        public string Rol { get; set; }
    }
}