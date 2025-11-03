using System.Web.Http;
using WebActivatorEx;
using FarmaciaAngeluzApi;
using Swashbuckle.Application;




[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace FarmaciaAngeluzApi
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                {

                    c.SingleApiVersion("v1", "FarmaciaAngeluzApi");

                })
                .EnableSwaggerUi(c =>
                {
                    c.DisableValidator();
                });
        }
    }
}
