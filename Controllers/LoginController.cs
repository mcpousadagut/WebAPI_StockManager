using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Web.Http;
using WebAPI_StockManager.Data;
using WebAPI_StockManager.Models;

namespace WebAPI_StockManager.Controllers
{
    [RoutePrefix("api/login")]
    public class LoginController : ApiController
    {
        private UsuarioLoginData nUsuario = new UsuarioLoginData();
        private const string ClaveSecreta = "zD2:1pT1'kLlqGu|<I58&1DcISPeYhc?";

        [HttpPost]
        [Route("loginUsuario")]
        [AllowAnonymous]
        public IHttpActionResult Login(LoginRequest request)
        {
            //Obtener usuario en BBDD
            var Usuario = nUsuario.LoginUsuario(request.Nombre);

            if (Usuario == null)
                return Unauthorized();

            //Validación de contraseña
            bool valido = BCrypt.Net.BCrypt.Verify(request.Contraseña, Usuario.Contraseña);
            if (!valido)
                return Unauthorized();

            //Generación de token
            var token = GenerarToken(Usuario);

            //Retornarmos datos
            return Ok(new
            {
                token = token,
                username = Usuario.Nombre,
                rol = Usuario.Rol
            });
        }

        // Generar token y su duración
        private string GenerarToken(UsuarioLogin Usuario)
        {
            var key = Encoding.UTF8.GetBytes(ClaveSecreta);

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, Usuario.Nombre),
            new Claim("role", Usuario.Rol),
            new Claim("idUsuario", Usuario.id_Usuario.ToString())
        };

            var creds = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: "StockManagerAPI",
                audience: "StockManagerAPP",
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}