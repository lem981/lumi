using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.WebPages;
using System.Web.Security;
using FrontEndDRM.BusinessLogic;
using System.Security.Principal;
using System.Web.Optimization;

namespace FrontEndDRM
{
    // Note: For instructions on enabling IIS6 or IIS7 classic mode, 
    // visit http://go.microsoft.com/?LinkId=9394801
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        { 

            DisplayModeProvider.Instance.Modes.Insert(0, new DefaultDisplayMode()
            {
                ContextCondition = (context => context.GetOverriddenUserAgent().IndexOf("iPad", StringComparison.OrdinalIgnoreCase) >= 0)
            });
            DisplayModeProvider.Instance.Modes.Insert(1, new DefaultDisplayMode()
            {
                ContextCondition =(context => context.GetOverriddenUserAgent().IndexOf("Mobile", StringComparison.OrdinalIgnoreCase) >= 0)
            });

            AreaRegistration.RegisterAllAreas();

            WebApiConfig.Register(GlobalConfiguration.Configuration);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleMobileConfig.RegisterBundles(BundleTable.Bundles);
           
        }


        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie != null)
            {
                FormsAuthenticationTicket username = FormsAuthentication.Decrypt(authCookie.Value);
                if (username == null)
                    return;

                try
                {
                    if (!(new LoginManager()).Login(username.Name))
                    {
                        HttpContext.Current.User = null;
                        return;
                    }
                }
                catch (Exception)
                {
                    HttpContext.Current.User = null;
                    return;
                }

                HttpContext.Current.User = new System.Security.Principal.GenericPrincipal(new GenericIdentity(username.Name), new string[] { });
            }
        }
    }

}