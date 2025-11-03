using System.Web.Mvc;

namespace FarmaciaAngeluzApi.Controllers
{
    public class RedirectController : Controller
    {
        public ActionResult ToSwagger()
        {
            return Redirect("/swagger/ui/index");
        }
    }
}