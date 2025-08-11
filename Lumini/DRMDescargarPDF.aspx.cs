using System;
using System.Web;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Log;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;
using System.Configuration;
using System.Collections.Generic;
using System.IO;

namespace Lumini                                                           
{
    public partial class DRMDescargarPDF : System.Web.UI.Page
    {

        public List<MaterialDRM> MaterialesAdjuntos
        {
            get { return (Session["materialesAdjuntosDRMSeleccionados"] != null) ? ((List<MaterialDRM>)Session["materialesAdjuntosDRMSeleccionados"]) : (new List<MaterialDRM>()); }
            set { Session.Add("materialesAdjuntosDRMSeleccionados", value); }
        }

        public static List<MaterialDRM> MaterialesSeleccionados
        {
            get { return (HttpContext.Current.Session["materialesDRMSeleccionados"] != null) ? ((List<MaterialDRM>)HttpContext.Current.Session["materialesDRMSeleccionados"]) : (new List<MaterialDRM>()); }
            set { HttpContext.Current.Session.Add("materialesDRMSeleccionados", value); }
        }

        //REQUERIR PARAMETRO ID EnvioDRM AND ID Material
        protected void Page_Load(object sender, EventArgs e)
        {
            EnvioDRM envio = null;
            string _marcaIAE            = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_IAE"];
            string _marcaGenerica       = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_GENERICA"];

            string _marcaProfesor       = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_PROFESOR"];
            string _marcaParticular     = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_PARTICULAR"];
            string _marcaInstitucion    = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_INSTITUCION"];
            string _marcaMiembro        = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_MIEMBRO"];
            string _marcaAustral        = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_AUSTRAL"];
            string _marcaOrganizacion   = ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_ORGANIZACION_NO_ACADEMICA"];

            var option=Request.Params["op"];

            if (option != string.Empty)
            {
                switch (option)
                {

                    case "materialacademico":

                        try
                        {
                            UsuarioDRM usuario = new UsuarioDRM { Nombre = "|Nombre|", Apellido = "|Apellido|" };
                            MaterialDRM material = (new MaterialDRMManager()).GetByID(Convert.ToInt32(Request.Params["IdMaterial"].ToString().Trim()));

                            if (Convert.ToInt32(Request.Params["IdEnvioDRM"].ToString().Trim()) != -1)
                                envio = (new EnvioDRMManager()).Get(Convert.ToInt32(Request.Params["IdEnvioDRM"].ToString().Trim()));

                            if ((Request.Params["usuarioDRM"] != null && Request.Params["usuarioDRM"].ToString().Trim() != string.Empty))
                                usuario = (new UsuarioDRMManager()).Get(Request.Params["usuarioDRM"].ToString().Trim());


                            byte[] _buffer = null;
                            _buffer = EnvioDRMManager.GeneraPDFconMarcaAgua(envio, material, usuario, false, _marcaIAE, _marcaGenerica);

                            viewPDF(_buffer);

                        }
                        catch (Exception ex)
                        {
                            logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.DRM_PDF, Modulos.DRM_PDF);
                            return;
                        }
                        break;

                    case "materialadjunto":

                        try
                        {
                          
                            UsuarioDRM usuario = new UsuarioDRM { Nombre = "|Nombre|", Apellido = "|Apellido|" };
                            MaterialDRM material = (new MaterialAdjuntoDRMManager()).Get(Convert.ToInt32(Request.Params["IdMaterial"].ToString().Trim()));

                            if (Convert.ToInt32(Request.Params["IdEnvioDRM"].ToString().Trim()) != -1)
                                envio = (new EnvioDRMManager()).Get(Convert.ToInt32(Request.Params["IdEnvioDRM"].ToString().Trim()));

                            if ((Request.Params["usuarioDRM"] != null && Request.Params["usuarioDRM"].ToString().Trim() != string.Empty))
                                usuario = (new UsuarioDRMManager()).Get(Request.Params["usuarioDRM"].ToString().Trim());


                            byte[] _buffer = null;
                            _buffer = EnvioDRMManager.GeneraPDFconMarcaAgua(envio, material, usuario, true, _marcaIAE, _marcaGenerica);

                            viewPDF(_buffer);

                        }
                        catch (Exception ex)
                        {
                            logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.DRM_PDF, Modulos.DRM_PDF);
                            return;
                        }

                        break;

                    case "materialadjuntonosave":

                        //Cuando el adjunto no esta guardado en la bd (Adjuntos)
                       
                        try
                        {
                            MaterialDRM material = new MaterialDRM();
                            material = this.MaterialesAdjuntos[Convert.ToInt32(Request.Params["Index"].ToString().Trim())];

                            UsuarioDRM usuario = new UsuarioDRM { Nombre = "|Nombre|", Apellido = "|Apellido|" };

                            byte[] _buffer = null;
                            _buffer = EnvioDRMManager.GeneraPDFconMarcaAgua((byte[])material.Documento, usuario, _marcaIAE, _marcaGenerica);

                            viewPDF(_buffer);

                        }
                        catch (Exception ex)
                        {
                            logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.DRM_PDF, Modulos.DRM_PDF);
                            return;
                            }
                       

                        break;

                    case "materialacademiconosave":

                        try
                        {
                            MaterialDRM material = new MaterialDRM();
                            material = MaterialesSeleccionados[Convert.ToInt32(Request.Params["Index"].ToString().Trim())];

                            UsuarioDRM usuario = new UsuarioDRM { Nombre = "|Nombre|", Apellido = "|Apellido|" };

                            byte[] _buffer = null;
                            _buffer = EnvioDRMManager.GeneraPDFconMarcaAgua(material, usuario, _marcaIAE, _marcaGenerica);

                            viewPDF(_buffer);

                        }
                        catch (Exception ex)
                        {
                            logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.DRM_PDF, Modulos.DRM_PDF);
                            return;
                        }

                        break;

                    case "iese":

                        byte[] file = null;
                        var pathIESE = System.Configuration.ConfigurationManager.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE_APERTURA"] + Request.Params["id"].ToString() + ".pdf";

                        UsuarioDRM user = new UsuarioDRM { Nombre = "|Nombre|", Apellido = "|Apellido|" };

                        if (File.Exists(pathIESE))
                        {
                            file = EnvioDRMManager.GeneraPDFconMarcaAgua(File.ReadAllBytes(pathIESE), user, _marcaIAE, _marcaGenerica);
                            viewPDF(file);
                        }

                        break;

                    case "materialacademicoPublishing":

                        try
                        {
                            MaterialDRM material = (new MaterialDRMManager()).GetByID(Convert.ToInt32(Request.Params["IdMaterial"].ToString().Trim()));

                            if (Convert.ToInt32(Request.Params["IdEnvioDRM"].ToString().Trim()) != -1)
                                envio = (new EnvioDRMManager()).Get(Convert.ToInt32(Request.Params["IdEnvioDRM"].ToString().Trim()));


                            byte[] _buffer = null;
                            _buffer = EnvioDRMManager.GeneraPDFconMarcaAgua(envio, material, envio.Destinatarios[0].UsuarioPublishing, envio.Destinatarios[0].Institucion, envio.Destinatarios[0].ParaUso, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion, _marcaOrganizacion);

                            viewPDF(_buffer);

                        }
                        catch (Exception ex)
                        {
                            logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.DRM_PDF, Modulos.DRM_PDF);
                            return;
                        }
                        break;
                }
            }


        }        

      
                           
        void viewPDF(byte[] pdf)
        {         
            Response.ContentType = "application/pdf";
            
            HttpContext.Current.Response.ClearContent();

            HttpContext.Current.Response.ClearHeaders();

            HttpContext.Current.Response.ContentType = "application/pdf";

            HttpContext.Current.Response.AddHeader("Content-Disposition", "inline;filename=temp.pdf");
           
            HttpContext.Current.Response.BinaryWrite(pdf);

            //HttpContext.Current.Response.End();            
        }
    }
}
