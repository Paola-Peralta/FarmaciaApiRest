using FarmaciaAngeluzApi.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace FarmaciaAngeluzApi
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();

            GlobalConfiguration.Configure(WebApiConfig.Register);

            // Filtros globales
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            // Rutas MVC
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            Database.SetInitializer<FarmaciaContext>(null);

        }
    }
}