using System;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;
using WebAPI_StockManager.Data;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Controllers
{
    [RoutePrefix("api/Producto")]
    [Authorize]
    public class ProductoController : ApiController
    {

        // clase helper para comprobar admins [Authorize(Roles = "...")] no funciona OWIN + web api 2.1
        private bool EsAdmin()
        {
            var identity = User.Identity as ClaimsIdentity;
            var rol = identity?.Claims.FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role)?.Value;
            return rol != null && rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);
        }

        // GET listar activos 
        [HttpGet]
        [Route("activos")]
        public IHttpActionResult GetActivos()
        {
            var productos = ProductoData.ListarActivos();
            return Ok(productos);
        }

        // GET listar Desactivados
        [HttpGet]
        [Route("desactivados")]
        public IHttpActionResult GetDesactivados()
        {
            var productos = ProductoData.ListarDesactivados();
            return Ok(productos);
        }

        // GET obtener 
        [HttpGet]
        [Route("obtenerid")]
        public IHttpActionResult Get(int id_Producto)
        {
            var producto = ProductoData.ObtenerProducto(id_Producto);
            if (producto == null)
                return NotFound();

            return Ok(producto);
        }

        // POST  insertar 
        [HttpPost]
        [Route("insertar")]
        public IHttpActionResult Post([FromBody] ProductoNuevoRequest nProducto)
        {
            var resultado = ProductoData.Insertar(nProducto);
            return Ok(resultado);
        }

        // PUT datos
        [HttpPut]
        [Route("actualizar")]
        public IHttpActionResult Put([FromBody] ProductoDatosRequest nProducto)
        {
            var resultado = ProductoData.ModificarDatos(nProducto);
            return Ok(resultado);
        }

        // PUT precio
        [HttpPut]
        [Route("precio")]
        public IHttpActionResult PutPrecio([FromBody] ProductoPrecioRequest nProducto)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = ProductoData.ModificarPrecio(nProducto);

            return Ok(resultado);
        }

        // PUT categoria
        [HttpPut]
        [Route("categorizar")]
        public IHttpActionResult PutCategorizar([FromBody] ProductoCategoriaRequest nProducto)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = ProductoData.CategorizarProducto(nProducto);

            return Ok(resultado);
        }

        // PUT activar
        [HttpPut]
        [Route("desactivar")]
        public IHttpActionResult PutDesactivar([FromBody] ProductoIdRequest nProducto)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = ProductoData.DesactivarProducto(nProducto.id_Producto);

            return Ok(resultado);
        }


        // PUT desactivar 
        [HttpPut]
        [Route("activar")]
        public IHttpActionResult PutActivar([FromBody] ProductoIdRequest nProducto)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = ProductoData.ActivarProducto(nProducto.id_Producto);

            return Ok(resultado);
        }
    }
}