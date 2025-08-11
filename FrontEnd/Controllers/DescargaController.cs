using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text;
using FrontEnd.BusinessLogic;
using System.IO;
using FrontEnd.Models;
using FrontEnd.Entities;
using System.Configuration;
using System.DirectoryServices;

namespace FrontEnd.Controllers
{
    

    public class DescargaController : BaseController
    {
        private LogManager _logManager = new LogManager();
        
        private string PDF_CASO = System.Configuration.ConfigurationSettings.AppSettings["PDF_CASO"];
        private string PDF_CASO_INGLES = System.Configuration.ConfigurationSettings.AppSettings["PDF_CASO_INGLES"];
        private string PDF_AYUDA = System.Configuration.ConfigurationSettings.AppSettings["PDF_AYUDA"];
        
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Material(string linkParams, int idModulo, DateTime fechaBloque, DateTime fechaGrilla, int idBloque, int idMaterial, string codigoMaterial, string tituloMaterial)
        {
            try
            {
                string titulo = DescargaManager.ConvertirCaracteresInvalidos(codigoMaterial).Trim() + "_" + DescargaManager.ConvertirCaracteresInvalidos(tituloMaterial).Trim();

                FileStream archivo;
                var userAgent = Request.UserAgent.ToLower();

                if (userAgent.Contains("android") && !userAgent.Contains("mobile")) 
                {
                    var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]);  

                    archivo = new DescargaManager().DescargarMaterial(linkParams, idModulo, fechaBloque, fechaGrilla, idBloque, idMaterial, user, titulo);

                    string virtualPath = this.DescargaAndroid(archivo);
                    return Redirect(virtualPath);
                   
                    Response.AppendHeader("Content-Disposition", "inline; filename=" + Path.GetFileName(archivo.Name));
                    Response.AppendHeader("Content-Length", archivo.Length.ToString());
                   
                    string contentType = String.Empty;
                    
                        switch (Path.GetExtension(archivo.Name))
                        {

                            case ".pdf":
                                contentType = "application/pdf";
                                break;
                            case ".xls":
                                contentType = "application/vnd.ms-excel";
                                break;
                            case ".xlsx":
                                contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                break;
                            case ".ppt":
                                contentType = "application/vnd.ms-powerpoint";
                                break;
                            case ".pptx":
                                contentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                                break;
                            case ".doc":
                                contentType = "application/msword";
                                break;
                            case ".docx":
                                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                                break;
                            default:
                                contentType = "application/octet-stream";
                                break;

                        }
                   
                    return File(archivo, contentType);
                }
                else
                {
                    var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]); 

                    archivo = new DescargaManager().DescargarMaterial(linkParams, idModulo, fechaBloque, fechaGrilla, idBloque, idMaterial, user, titulo);
                    Response.AppendHeader("Content-Disposition", "inline; filename=\"" + Path.GetFileName(archivo.Name)+"\"");
                    switch (Path.GetExtension(archivo.Name)) { 
                        case ".pdf":
                            return File(archivo, "application/pdf");
                        case ".xls":
                            return File(archivo, "application/vnd.ms-excel");
                        case ".xlsx":
                            return File(archivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                        case ".ppt":
                            return File(archivo, "application/vnd.ms-powerpoint");
                        case ".pptx":
                            return File(archivo, "application/vnd.openxmlformats-officedocument.presentationml.presentation");
                        case ".doc":
                            return File(archivo, "application/msword");
                        case ".docx":
                            return File(archivo, "application/vnd.openxmlformats-officedocument.wordprocessingml.document");
                        
                            
                    }
                    return File(archivo, "application/octet-stream");
                    
                }
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        public ActionResult MaterialExtracurricular(string linkParams)
        {
            try
            {
                var userAgent = Request.UserAgent.ToLower();
                var archivo = new DescargaManager().DescargaMaterialExtracurricular(linkParams);
                if (userAgent.Contains("android"))
                {
                    string virtualPath = this.DescargaAndroid(archivo);
                    return Redirect(virtualPath);
                }
                Response.AppendHeader("Content-Disposition", "inline; filename=" + Path.GetFileName(archivo.Name));
                return File(archivo, "application/pdf");
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message,ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }





        public ActionResult MaterialZip(string linkParams, int idModulo, DateTime fechaBloque, DateTime fechaGrilla, int idBloque, int idMaterial, string codigoMaterial, string tituloMaterial)
        {
            try
            {
                FileStream archivo;
                string titulo = DescargaManager.ConvertirCaracteresInvalidos(codigoMaterial).Trim() + "_" + DescargaManager.ConvertirCaracteresInvalidos(tituloMaterial).Trim();

                var userAgent = Request.UserAgent.ToLower();
                if (userAgent.Contains("android")) 
                {
                    var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]); 

                    archivo = new DescargaManager().DescargarMaterialZip(linkParams, idModulo, fechaBloque, fechaGrilla, idBloque, idMaterial, user, titulo);
                    string virtualPath = this.DescargaAndroid(archivo);
                    return Redirect(virtualPath);
                }
                else
                {
                    var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]); 

                    archivo = new DescargaManager().DescargarMaterialZip(linkParams, idModulo, fechaBloque, fechaGrilla, idBloque, idMaterial, user, titulo);
                    return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
                }
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        public ActionResult Bloque(string linkParams, int idModulo, DateTime fechaBloque, int idBloque, string materia, string horario)
        {
            try
            {
                var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]); 

                var archivo = new DescargaManager().DescargarBloque(linkParams, idModulo, fechaBloque, idBloque, user, materia, horario);
                var userAgent = Request.UserAgent.ToLower();
                if (userAgent.Contains("android"))
                {
                    string virtualPath = this.DescargaAndroid(archivo);
                    return Redirect(virtualPath);
                }
                return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        public ActionResult BloqueFecha(string linkParams, int idModulo, DateTime fechaGrilla)
        {
            try
            {
                var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]); 

                var archivo = new DescargaManager().DescargarBloquePorFecha(linkParams, idModulo, fechaGrilla, user);
                var userAgent = Request.UserAgent.ToLower();
                if (userAgent.Contains("android"))
                {
                    string virtualPath = this.DescargaAndroid(archivo);
                    return Redirect(virtualPath);
                }
                return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            
            }
        }

        public ActionResult Envio(string linkParams, int idModulo)
        {
            try
            {
                var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]); 

                var archivo = new DescargaManager().DescargarEnvio(linkParams, idModulo, user);
                var userAgent = Request.UserAgent.ToLower();
                if (userAgent.Contains("android"))
                {
                    string virtualPath = this.DescargaAndroid(archivo);
                    return Redirect(virtualPath);
                }
                return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        public ActionResult Caso() {
            try
            {
                FileStream file = null;
                if (System.Threading.Thread.CurrentThread.CurrentUICulture.Name.StartsWith("es"))
                {
                    file = System.IO.File.OpenRead(PDF_CASO);
                }
                else 
                {
                    file = System.IO.File.OpenRead(PDF_CASO_INGLES);
                }
                 
                var userAgent = Request.UserAgent.ToLower();
                if (userAgent.Contains("android"))
                {
                    string virtualPath = this.DescargaAndroid(file);
                    return Redirect(virtualPath);
                }
                return File(file, "application/pdf");
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        public ActionResult Ayuda() {
            try
            {
                var file = System.IO.File.OpenRead(PDF_AYUDA);
                var userAgent = Request.UserAgent.ToLower();
                if (userAgent.Contains("android"))
                {
                    string virtualPath = this.DescargaAndroid(file);
                    return Redirect(virtualPath);
                }
                return File(file, "application/pdf");
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        
        }

        public string DescargaAndroid(FileStream archivo) 
        {
            string folder = this.HttpContext.Server.MapPath("/"+System.Configuration.ConfigurationManager.AppSettings["DESCARGAS_ANDROID"]);
            string tempFolderName = "temp" + DateTime.Now.Ticks.ToString();
            string tempFolderFullPath = folder + "\\" + tempFolderName;

            var dirs = System.IO.Directory.GetDirectories(folder);
            foreach (string dir in dirs)
            {
                if (((TimeSpan)(DateTime.Now - Directory.GetCreationTime(dir))).TotalMinutes > Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["INTERVALO_DESCARGAS_ANDROID"]))
                    Directory.Delete(dir, true);
            }

            System.IO.Directory.CreateDirectory(tempFolderFullPath);

            FileStream fileStream = System.IO.File.Create(tempFolderFullPath + "\\" + Path.GetFileName(archivo.Name), (int)archivo.Length);
            byte[] bytesInStream = new byte[archivo.Length];
            archivo.Read(bytesInStream, 0, bytesInStream.Length);
            fileStream.Write(bytesInStream, 0, bytesInStream.Length);
            fileStream.Close();

            return "/"+ System.Configuration.ConfigurationManager.AppSettings["DESCARGAS_ANDROID"] + "/" + tempFolderName + "/" + Path.GetFileName(archivo.Name);
        }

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
