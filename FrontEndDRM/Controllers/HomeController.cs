using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FrontEndDRM.Models;
using FrontEndDRM.Helpers;
using FrontEndDRM.BusinessLogic;
using FrontEndDRM.Resources;
using Lumini.BusinessEntities.EnviosDRM;
using System.Collections.Generic;
using AutoMapper;

namespace FrontEndDRM.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        //
        // GET: /Home/
      //  private LogManager _logManager = new LogManager();

        public ActionResult SetCulture(string culture)
        {
            // Validate input
            culture = CultureHelper.GetImplementedCulture(culture);
            // Save culture in a cookie
            HttpCookie cookie = Request.Cookies["_culture"];
            if (cookie != null)
                cookie.Value = culture;   // update cookie value
            else
            {
                cookie = new HttpCookie("_culture");
                cookie.Value = culture;
                cookie.Expires = DateTime.Now.AddYears(1);
            }
            Response.Cookies.Add(cookie);

            return RedirectToAction("Index");
        }

       
        public ActionResult Index()
        {
            Models.EnvioDRMViewModel mEnvioDRM = new EnvioDRMViewModel();

            List<Entities.EnvioDRMFrontEnd> envios = (new EnvioDRMManager()).GetAllEnviosDRMOrderByAnio(HttpContext.User.Identity.Name);


            if (!envios.ToList().Any())
                return RedirectToAction("SinPermisos", "Error");

            ViewBag.EnviosDRM = envios;

            return View(mEnvioDRM);
        }

        [OutputCache(Duration = 0)]
        public ActionResult BindListado(int envioId)
        {
            try
            {
                Models.EnvioDRMViewModel mEnvioDRM  = new EnvioDRMViewModel();

                Entities.EnvioDRMFrontEnd envio = (new EnvioDRMManager()).GetAllEnviosDRM(HttpContext.User.Identity.Name).Single(e => e.IdEnvio == envioId);

                Mapper.DynamicMap(envio, mEnvioDRM);
              
                mEnvioDRM.isCaducado = envio.FechaCaducidad < DateTime.Now ? true : false;

                return PartialView("ListadoPartialView", mEnvioDRM);
            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }
      
    }
}
