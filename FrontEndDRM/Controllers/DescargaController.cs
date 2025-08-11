using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text;
using FrontEndDRM.BusinessLogic;
using System.IO;
using FrontEndDRM.Models;
using FrontEndDRM.Entities;



namespace FrontEndDRM.Controllers
{
    

    public class DescargaController : BaseController
    {
        private LogManager _logManager = new LogManager();
        
        //private string PDF_CASO         = System.Configuration.ConfigurationSettings.AppSettings["PDF_CASO"];
        //private string PDF_CASO_INGLES  = System.Configuration.ConfigurationSettings.AppSettings["PDF_CASO_INGLES"];
        private string PDF_AYUDA        = System.Configuration.ConfigurationSettings.AppSettings["PDF_AYUDA"];
        
        
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Material(int IdEnvio, int IdMaterial, string TituloMaterial)
        {
            byte[] _buffer = null;
            try
            {
                _buffer = new DescargaManager().DescargarMaterial(IdEnvio, IdMaterial, System.Web.HttpContext.Current.User.Identity.Name);

            }
            catch (Exception ex) 
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }

            ZipDRMManager zipm = new ZipDRMManager();
            string filename = zipm.ConvertirCaracteresInvalidos(zipm.TruncateTitulo(TituloMaterial)) + ".pdf";

            Response.AppendHeader("Content-Disposition", "inline; filename=\"" + filename + "\"");
            return File(_buffer, "application/pdf");
        }

        public ActionResult MaterialAcademico(int IdEnvio, int IdMaterial, string TituloMaterial)
        {
            byte[] _buffer = null;
            try
            {
                _buffer = new DescargaManager().DescargarMaterialAcademico(IdEnvio, IdMaterial, System.Web.HttpContext.Current.User.Identity.Name);

            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
            ZipDRMManager zipm = new ZipDRMManager();
            string filename = zipm.ConvertirCaracteresInvalidos(zipm.TruncateTitulo(TituloMaterial)) + ".pdf";

            Response.AppendHeader("Content-Disposition", "inline; filename=\"" + filename + "\"");
            return File(_buffer, "application/pdf");
        }

        public ActionResult MaterialZip(int IdEnvio, int IdMaterial, string materialName)
        {
            FileStream archivo = null;
            try
            {
                archivo = new DescargaManager().DescargarMaterialZip(IdEnvio, IdMaterial, System.Web.HttpContext.Current.User.Identity.Name, materialName);

            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }


            return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
        }

        public ActionResult MaterialAcademicoZip(int IdEnvio, int IdMaterial, string materialName)
        {
            FileStream archivo = null;
            try
            {
                archivo = new DescargaManager().DescargarMaterialAcademicoZip(IdEnvio, IdMaterial, System.Web.HttpContext.Current.User.Identity.Name, materialName);

            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }


            return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
        }


        public ActionResult Envio(int IdEnvio)
        {
            FileStream archivo = null;
            try
            {
                archivo = new DescargaManager().DescargarEnvioZip(IdEnvio, System.Web.HttpContext.Current.User.Identity.Name);
            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }

            return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
        }


     

/* 
        public ActionResult MaterialZip(string linkParams, int idModulo, DateTime fechaBloque, DateTime fechaGrilla, int idBloque, int idMaterial, string codigoMaterial, string tituloMaterial)
        {
            try
            {
                FileStream archivo;
                string titulo = DescargaManager.ConvertirCaracteresInvalidos(codigoMaterial).Trim() + "_" + DescargaManager.ConvertirCaracteresInvalidos(tituloMaterial).Trim();

                var userAgent = Request.UserAgent.ToLower();
                if (userAgent.Contains("android")) 
                {
                    archivo = new DescargaManager().DescargarMaterialZip(linkParams, idModulo, fechaBloque, fechaGrilla, idBloque, idMaterial, System.Web.HttpContext.Current.User.Identity.Name, titulo);
                    string virtualPath = this.DescargaAndroid(archivo);
                    return Redirect(virtualPath);
                }
                else
                {
                    archivo = new DescargaManager().DescargarMaterialZip(linkParams, idModulo, fechaBloque, fechaGrilla, idBloque, idMaterial, System.Web.HttpContext.Current.User.Identity.Name, titulo);
                    return File(archivo, "application/zip", Path.GetFileName(archivo.Name));
                }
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
    */

        
    }

}
