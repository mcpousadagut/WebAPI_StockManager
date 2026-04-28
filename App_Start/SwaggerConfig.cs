using Swashbuckle.Application;
using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Web.Http;
using WebActivatorEx;

[assembly: PreApplicationStartMethod(typeof(WebAPI_StockManager.SwaggerConfig), "Register")]

namespace WebAPI_StockManager
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(
                    c =>
                    {
                        c.SingleApiVersion("v1", "StockManager API");

                        // JWT header
                        c.OperationFilter<AuthorizationHeaderParameterOperationFilter>();

                    })
                .EnableSwaggerUi();
        }

        public class AuthorizationHeaderParameterOperationFilter : IOperationFilter
        {
            public void Apply(
                Operation operation,
                SchemaRegistry schemaRegistry,
                System.Web.Http.Description.ApiDescription apiDescription)
            {
                if (operation.parameters == null)
                    operation.parameters = new List<Parameter>();

                operation.parameters
                    .Add(
                        new Parameter
                        {
                            name = "Authorization",
                            @in = "header",
                            description = "JWT Authorization header. Ejemplo: 'Bearer {token}'",
                            required = false,
                            type = "string"
                        });
            }
        }
    }
}
