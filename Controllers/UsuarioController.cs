using System;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Web.Http;
using WebAPI_StockManager.Data;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Controllers
{
    [RoutePrefix("api/Usuario")]
    public class UsuarioController : ApiController
    {
        // clase helper para comprobar admins [Authorize(Roles = "...")] no funciona OWIN + web api 2.1
        private bool EsAdmin()
        {
            var identity = User.Identity as ClaimsIdentity;
            var rol = identity?.Claims.FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role)?.Value;
            return rol != null && rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);
        }

        // GET 
        [HttpGet]
        [Route("listar")]
        [Authorize]
        public IHttpActionResult Get()
        {
            if (!EsAdmin())
                return Unauthorized();

            return Ok(UsuarioData.Listar());
        }

        // GET 
        [HttpGet]
        [Route("obtener")]
        [Authorize]
        public IHttpActionResult Get(int id_Usuario)
        {
            return Ok(UsuarioData.ObtenerUsuario(id_Usuario));
        }

        // POST 
        [HttpPost]
        [Route("insertar")]
        [AllowAnonymous]
        public IHttpActionResult Post([FromBody] UsuarioRequest nUsuario)
        {
            return Ok(UsuarioData.Insertar(nUsuario));
        }

        // PUT 
        [HttpPut]
        [Route("actualizar")]
        [Authorize]
        public IHttpActionResult Put([FromBody] UsuarioDatosRequest nUsuario)
        {
            return Ok(UsuarioData.ModificarDatos(nUsuario));
        }

        // PUT password
        [HttpPut]
        [Route("password")]
        [Authorize]
        public IHttpActionResult PutContraseña([FromBody] UsuarioContraseñaRequest nUsuario)
        {
            return Ok(UsuarioData.ModificarContraseña(nUsuario));
        }

        // PUT restablecer contraseña
        [HttpPut]
        [Route("restablecerContraseña")]
        [AllowAnonymous]
        public IHttpActionResult RestablecerContraseña([FromBody] RestablecerContraseñaRequest nUsuario)
        {
            if (nUsuario == null || string.IsNullOrEmpty(nUsuario.Nombre) || string.IsNullOrEmpty(nUsuario.Apellido))
                return BadRequest("Datos incompletos");

            bool exito = UsuarioData.ResetearContraseña(nUsuario);

            if (exito)
                return Ok(new { mensaje = "Contraseña actualizada correctamente" });
            else
                return Content(HttpStatusCode.NotFound, new { mensaje = "Usuario no encontrado" });
        }

        // PUT rol
        [HttpPut]
        [Route("rol")]
        [Authorize]
        public IHttpActionResult PutRol([FromBody] UsuarioRolRequest nUsuario)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = UsuarioData.ModificarRol(nUsuario);

            return Ok(resultado);
        }

        // DELETE
        [HttpDelete]
        [Route("eliminar")]
        [Authorize]
        public IHttpActionResult Delete([FromBody] UsuarioIdRequest nUsuario)
        {
            if (!EsAdmin())
                return Unauthorized();

            var resultado = UsuarioData.EliminarUsuario(nUsuario.id_Usuario);

            return Ok(resultado);
        }
    }
}