using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FrontEnd.Models;
using FrontEnd.BusinessLogic;
using FrontEnd.Seguridad;
using FrontEnd.Helpers;
using Rotativa.Options;

namespace FrontEnd.Controllers
{
    public class HomeController : BaseController
    {
        //
        // GET: /Home/
        private LogManager _logManager = new LogManager();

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
            HomeViewModel model;
   
            model = new HomeViewModel();
            model.Programas = model.GetProgramasOrdenadosPorAnio(model.GetProgramas());
            if (!model.Programas.Any())
                    return RedirectToAction("SinPermisos", "Error");
            ViewBag.FechaInicial = model.Fechas.Lunes;
            return View(model);
        }        

        public ActionResult Logout(){
            var httpContext = new HttpContextWrapper(System.Web.HttpContext.Current);
            var _response = httpContext.Response;

            HttpCookie cookie = new HttpCookie("fileopen")
            {
                Expires = DateTime.Now.AddDays(-1) 
            };
            _response.Cookies.Set(cookie);

            return Redirect("http://www.iae.edu.ar/");
        }
        public ActionResult BindGrid(string fecha,string programa, string modulo, string materia) {
            try
            {
                var fechaDT = Convert.ToDateTime(fecha);
                var m = new HomeViewModel(fechaDT, Convert.ToInt32(programa), Convert.ToInt32(modulo), Convert.ToInt32(materia));

                GuardarProgrModYMat(Convert.ToInt32(programa), Convert.ToInt32(modulo), Convert.ToInt32(materia));
                ViewBag.FechaInicial = m.Fechas.Lunes;
                ViewBag.FechaPrograma = m.Fechas.FechaInicial;
                ViewBag.FechaFinal = m.Fechas.FechaFinal;
                return PartialView("GrillaCalendarioPartialView", m);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index","Error");
            }
        }
        public ActionResult PageBack(string fecha,int programa, int modulo, int materia,string fechaInicio) {
            try
            {
                var fechaDT = Convert.ToDateTime(fecha);
                var fechaPrograma = Convert.ToDateTime(fechaInicio);
                var m = new HomeViewModel(fechaDT, "Prev", programa, modulo, materia, fechaPrograma);
                ViewBag.FechaInicial = m.Fechas.Lunes;
                ViewBag.FechaPrograma = m.Fechas.FechaInicial;
                ViewBag.FechaFinal = m.Fechas.FechaFinal;
                return PartialView("GrillaCalendarioPartialView", m);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        public ActionResult PageNext(string fecha, int programa, int modulo, int materia,string fechaFin)
        {
            try
            {
                var fechaDT = Convert.ToDateTime(fecha);
                var fechaFinPrograma = Convert.ToDateTime(fechaFin);
                var m = new HomeViewModel(fechaDT, "Next", programa, modulo, materia, fechaFinPrograma);
                ViewBag.FechaInicial = m.Fechas.Lunes;
                ViewBag.FechaPrograma = m.Fechas.FechaInicial;
                ViewBag.FechaFinal = m.Fechas.FechaFinal;
                return PartialView("GrillaCalendarioPartialView", m);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
                
            }
        }

        public ActionResult BindFechasMobile(int programa, int modulo, int materia) {
            try
            {
                var m = new HomeViewModel(programa, modulo, materia);
                return PartialView("FechasMobilePartialView", m);
            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }
        
        [OutputCache(Duration=0)]
        public ActionResult BindListado(int programa, int modulo, int materia)
        {
            try
            {
                GuardarProgrModYMat(programa, modulo, materia);

                var m = new HomeViewModel(programa, modulo, materia);
                return PartialView("ListadoPartialView", m);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        private static void GuardarProgrModYMat(int programa, int modulo, int materia)
        {
            System.Web.HttpContext.Current.Session["Programa"] = programa;
            System.Web.HttpContext.Current.Session["Modulo"] = modulo;
            System.Web.HttpContext.Current.Session["Materia"] = materia;
            System.Web.HttpContext.Current.Session["NombreMateria"] = string.Empty;

            var filtroModelos = new FiltrosViewModel();

            foreach (var programaActual in filtroModelos.GetProgramas())
            {
                if (programaActual.Id == programa)
                {
                    System.Web.HttpContext.Current.Session["NombrePrograma"] = programaActual.Valor;
                    foreach (var moduloActual in filtroModelos.GetModulos(programa))
                    {
                        if (moduloActual.Id == modulo)
                        {
                            System.Web.HttpContext.Current.Session["NombreModulo"] = moduloActual.Valor;
                            if (materia != -1)
                            {
                                foreach (var materiaActual in filtroModelos.GetMaterias(programa, modulo))
                                {
                                    if (materiaActual.Id == materia)
                                    {
                                        System.Web.HttpContext.Current.Session["NombreMateria"] = materiaActual.Valor;
                                        break;
                                    }
                                }
                            }
                            break;
                        }
                    }
                    break;
                }
            }
        }

        [OutputCache(Duration=0)]
        public ActionResult BindListadoBloque(int programa, int modulo, int materia,int idBloque) {
            try
            {
                var m = new HomeViewModel(programa, modulo, materia, idBloque);
                return PartialView("ListadoPartialView", m);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

        [OutputCache(Duration = 0)]
        public ActionResult BindListadoFecha(int programa, int modulo, int materia,string fecha)
        {
            try
            {
                var fechaDT = Convert.ToDateTime(fecha);
                var m = new HomeViewModel(programa, modulo, materia, fechaDT);
                return PartialView("ListadoPartialView", m);
            }
            catch (Exception ex) {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        
        }

        [OutputCache(Duration = 0)]
        public ActionResult BindListadoFechaMobile(int programa, int modulo, int materia, string fecha)
        {
            try
            {
                var fechaDT = Convert.ToDateTime(fecha);
                var m = new HomeViewModel(programa, modulo, materia, fechaDT);
                return PartialView("ListadoMobilePartialView", m);
            }
            catch (Exception ex)
            {
                _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }

        }

       /* 
        public ActionResult VistaPDF()
        {
            var programa = System.Convert.ToInt32(System.Web.HttpContext.Current.Session["Programa"]);
            var modulo = System.Convert.ToInt32(System.Web.HttpContext.Current.Session["Modulo"]);
            var materia = System.Convert.ToInt32(System.Web.HttpContext.Current.Session["Materia"]);
            var m = new HomeViewModel(programa, modulo, materia);
            return View("PDF", m);
        }
        */

        public ActionResult GenerarPDF() 
        {
            try
            {
                var programa = System.Convert.ToInt32(System.Web.HttpContext.Current.Session["Programa"]);
                var modulo = System.Convert.ToInt32(System.Web.HttpContext.Current.Session["Modulo"]);
                var materia = System.Convert.ToInt32(System.Web.HttpContext.Current.Session["Materia"]);
                var nombrePrograma = System.Web.HttpContext.Current.Session["NombrePrograma"];

                var mensajeFooter = string.Empty;

                var culture = System.Threading.Thread.CurrentThread.CurrentUICulture;
                if (culture.Name.Contains("es"))
                {
                    mensajeFooter = "Pagina [page] de [toPage]. Horario Impreso el " + DateTime.Now.ToString("d/MM/yyyy") + " – El mismo está sujeto a modificaciones que deberán ser validadas en el Portal de Material Académico.";
                }
                else
                {
                    mensajeFooter = "Page [page] of [toPage]. Schedule Printed on " + DateTime.Now.ToString("MM/d/yyyy") + " - This schedule could be changed therefore we suggest checking the current schedule on Academic Material Portal.";
                }

                var m = new HomeViewModel(programa, modulo, materia);

                var fechaDelDiaFormateada = string.Format("{0:dd_MM_yyyy}", DateTime.Now);
                var nombreMateriaOModulo = (materia == -1) ? System.Web.HttpContext.Current.Session["NombreModulo"].ToString().Trim() : System.Web.HttpContext.Current.Session["NombreMateria"].ToString().Trim();
                var tituloArchivoPDF = DescargaManager.ConvertirCaracteresInvalidos(nombrePrograma.ToString().Trim());
                var almacenadorNombre = string.Empty;
                var cantCaractMax = 70;

                if (tituloArchivoPDF.Length < 70)
                {
                    almacenadorNombre = DescargaManager.ConvertirCaracteresInvalidos(nombreMateriaOModulo).ToString().Trim();
                    if ((tituloArchivoPDF.Length + almacenadorNombre.Length) < 70)
                    { tituloArchivoPDF += "_" + almacenadorNombre; }
                }
                else { tituloArchivoPDF = tituloArchivoPDF.Substring(0, cantCaractMax); }

                tituloArchivoPDF += fechaDelDiaFormateada + ".pdf";
                
                return new Rotativa.ViewAsPdf("PDF", m)
                {
                PageSize = Size.A4,
                PageOrientation = Orientation.Portrait,
                PageMargins = { Left = 25 },
                FileName = tituloArchivoPDF,
                CustomSwitches = "--print-media-type --footer-center \"" + mensajeFooter + "\" --footer-font-size 6 --lowquality",
                };
            }
            catch (Exception ex)
            {
               _logManager.Log(ex.Message, ex.StackTrace);
                return RedirectToAction("Index", "Error");
            }
        }

    }
}
