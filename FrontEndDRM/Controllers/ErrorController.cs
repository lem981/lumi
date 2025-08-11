using System.Web.Mvc;

namespace FrontEndDRM.Controllers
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
