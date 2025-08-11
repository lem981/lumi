using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FrontEndDRM.Models;
using FrontEndDRM.Helpers;
using FrontEndDRM.BusinessLogic;
using System.Web.Security;


namespace FrontEndDRM.Controllers
{
    public class LoginController : BaseController
    {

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
            return Redirect(Request.UrlReferrer.ToString());
        }

        [AllowAnonymous]
        public ActionResult Index()
        {
            LoginViewModel model;
   
            model = new LoginViewModel();
            ViewBag.Success = false;
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult RecoveryPassword()
        {
            EmailViewModel model;

            model = new EmailViewModel();
            ViewBag.Success = false;

            return View(model);
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult RecoveryPassword(Models.EmailViewModel Email)
        {
            if (!ModelState.IsValid)
                return View(Email);

            try
            {
                if (!(new LoginManager()).SendMailRecoveryPassword(Email.mail))
                {
                    this.ModelState.AddModelError("mail", Resources.Resources.RecoveryPasswordMail);
                    return View(Email);
                }

                ViewBag.Success = true;
            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }

            return View("Index");
        }


        [AllowAnonymous]
        [HttpPost]
        public ActionResult Index(Models.LoginViewModel Login, string ReturnURL)
        {
           
            if (!ModelState.IsValid)
                return View(Login);

            try
            {
                if (!(new LoginManager()).Login(Login.Username, Login.Password))
                {
                    this.ModelState.AddModelError("Password", Resources.Resources.InvalidPassword);
                    return View(Login);
                }

                FormsAuthentication.SetAuthCookie(Login.Username, false);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);

                this.ModelState.AddModelError("Password", Resources.Resources.InvalidPassword);
                return View(Login);
            }

        }


        public ActionResult Logout(){

            FormsAuthentication.SignOut();

            return RedirectToAction("Index", "Login");
        }
      
    }
}
