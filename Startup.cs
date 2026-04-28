using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin;
using Microsoft.Owin.Security.Jwt;
using Owin;
using System.Security.Claims;
using System.Text;
using System.Web.Http;

[assembly: OwinStartup(typeof(WebAPI_StockManager.Startup))]

namespace WebAPI_StockManager
{
    public class Startup
    {
        private const string ClaveSecreta = "zD2:1pT1'kLlqGu|<I58&1DcISPeYhc?";

        public void Configuration(IAppBuilder app)
        {
            //Configuración JWT
            ConfigureAuth(app);

            //Configuración Web API
            HttpConfiguration config = new HttpConfiguration();
            WebApiConfig.Register(config);

            //Activar Web API
            app.UseWebApi(config);

            // Redirigir la raíz a /swagger
            app.Use(async (context, next) =>
            {
                if (context.Request.Path.Value == "/")
                {
                    context.Response.Redirect("/swagger");
                    return;
                }
                await next.Invoke();
            });
        }

        private void ConfigureAuth(IAppBuilder app)
        {
            var key = Encoding.UTF8.GetBytes(ClaveSecreta);

            app.UseJwtBearerAuthentication(new JwtBearerAuthenticationOptions
            {
                TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "StockManagerAPI",
                    ValidateAudience = true,
                    ValidAudience = "StockManagerAPP",
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = "role"
                }
            });
        }
    }
}