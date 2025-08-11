using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FrontEnd.Entities;
using FrontEnd.BusinessLogic.MaterialDigital_WS;
using System.Web.Script.Serialization;
using System.Configuration;
using System.DirectoryServices;

namespace FrontEnd.Controllers
{
    public class FiltrosController : Controller
    {
        //
        // GET: /Filtros/
        private MaterialDigitalSoapClient _service = new MaterialDigitalSoapClient();
        private BusinessLogic.LogManager _logManager= new BusinessLogic.LogManager();
        private string USUARIO_MATERIAL_ACADEMICO = System.Configuration.ConfigurationSettings.AppSettings["USUARIO_MATERIAL_ACADEMICO"].ToString().ToLower();
      
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetModulos(int programaId)
        {
            try
            {
                var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]);
                string modulos = String.Empty;

                if (user.ToLower() == USUARIO_MATERIAL_ACADEMICO)
                {
                    modulos = _service.GetModulosEnCalidad(user, programaId);
                }
                else
                {
                    modulos = _service.GetModulos(user, programaId);
                }
                List<FilterWrapper> mw = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(modulos);
                return Json(mw, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message,ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        public ActionResult GetMaterias(int programaId,int moduloId)
        {
            try
            {
                var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]);
                string materias = String.Empty;

                if (user.ToLower() == USUARIO_MATERIAL_ACADEMICO)
                {
                    materias = _service.GetMateriasEnCalidad(user, programaId, moduloId);
                }
                else
                {
                    materias = _service.GetMaterias(user, programaId, moduloId);
                }
                List<FilterWrapper> mw = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(materias);
                return Json(mw, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            
            }
        }

        /// <summary>
        /// Retorna el userPrincipalName del usuario del ad
        /// </summary>
        /// <param name="userName"></param>
        public string GetUserPrincipalName(string userName)
        {
            DirectoryEntry entry = getDirectoryEntry();

            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("userPrincipalName");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return string.Empty;

            foreach (SearchResult result in results)
            {
                if (null == result)
                    continue;

                if (result.Properties["userPrincipalName"].Count > 0)
                    return result.Properties["userPrincipalName"][0].ToString();
            }

            return string.Empty;
        }

        private DirectoryEntry getDirectoryEntry()
        {
            string domainAndUsername = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
            DirectoryEntry entry = new DirectoryEntry(ConfigurationSettings.AppSettings["LDAP_PATH"], domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

            return entry;
        }
    }
}
