using System.Web.Mvc;

namespace FrontEnd.Controllers
{
    public class ErrorController : BaseController
    {
        //
        // GET: /Error/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /Error/

        public ActionResult SinPermisos()
        {
            return View();
        }
    }
}
