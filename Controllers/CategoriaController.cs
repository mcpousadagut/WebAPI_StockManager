using System;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;
using WebAPI_StockManager.Data;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Controllers
{
    [RoutePrefix("api/Categoria")]
    [Authorize]
    public class CategoriaController : ApiController
    {
        // método helper para comprobar admins [Authorize(Roles = "...")] no funciona OWIN + web api 2.1
        private bool EsAdmin()
        {
            var identity = User.Identity as ClaimsIdentity;
            var rol = identity?.Claims.FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role)?.Value;
            return rol != null && rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);
        }

        // POST admin 
        [HttpPost]
        [Route("insertar")]
        public IHttpActionResult Post([FromBody] CategoriaRequest nCategoria)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = CategoriaData.Insertar(nCategoria);
            return Ok(resultado);
        }
        // GET 
        [HttpGet]
        [Route("listar")]
        public IHttpActionResult Get()
        {
            var categorias = CategoriaData.Listar();
            return Ok(categorias);
        }

        // GET 
        [HttpGet]
        [Route("obtener")]
        public IHttpActionResult Get(int id_Categoria)
        {
            var categoria = CategoriaData.ObtenerCategoria(id_Categoria);
            if (categoria == null)
                return NotFound();

            return Ok(categoria);
        }

        // PUT admin
        [HttpPut]
        [Route("modificar")]
        public IHttpActionResult Put([FromBody] Categoria nCategoria)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = CategoriaData.ModificarCategoria(nCategoria);

            return Ok(resultado);
        }


        // DELETE admin
        [HttpDelete]
        [Route("eliminar")]
        public IHttpActionResult Delete([FromBody] CategoriaIdRequest nCategoria)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = CategoriaData.EliminarCategoria(nCategoria.id_Categoria);

            return Ok(resultado);
        }

    }
}