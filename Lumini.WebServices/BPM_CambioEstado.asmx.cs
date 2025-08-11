using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Log;
using Lumini.BusinessLogic.Enumeraciones;
using System.IO;
using Lumini.BusinessLogic.Security;
using System.Net.Mail;

namespace Lumini.WebServices
{
    /// <summary>
    /// Summary description for BPM_CambioEstado
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class BPM_CambioEstado : System.Web.Services.WebService
    {

        [WebMethod]
        public void AsignarEstado(int idMaterialAcademico, string estado)
        {
            switch (estado.ToLower())
            { 
                case "borrador":
                    Logic.CombioEstadoLogic.CambiarEstado(idMaterialAcademico, Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Borrador);
                    break;

                case "publicadointerior":
                    Logic.CombioEstadoLogic.CambiarEstado(idMaterialAcademico, Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado_Interior);
                    break;

                case "publicado":
                    Logic.CombioEstadoLogic.CambiarEstado(idMaterialAcademico, Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado);
                    break;

                case "esperandoverificacion":
                    Logic.CombioEstadoLogic.CambiarEstado(idMaterialAcademico, Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Verificar );
                    break;

                case "esperandoregistracion":
                    Logic.CombioEstadoLogic.CambiarEstado(idMaterialAcademico, Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Registrar);
                    break;

                case "esperandorevision":
                    Logic.CombioEstadoLogic.CambiarEstado(idMaterialAcademico, Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Revisar);
                    break;


                default:                        
                        string _error = string.Format("El estado {0} no se encuentra registrado en Lumini.", estado);
                        logManager.LogError(_error,Procesos.BPM_CambioEstado,Modulos.WebServices_BPM);
                        Exception _newEx = new Exception(_error);                       
                        _newEx.Source = "Lumini_WebServer_BPM_CambioEstado";
                        throw _newEx;
            }                
        }

        [WebMethod]
        public void EnviarNotificacion(int IdMaterial, string TipoNotificacion, string estado)
        {
            DateTime fechaNotif;
            int diasDemora;
            string mailToNotif = System.Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["workflowMailTo"]);
            
            
            if (estado.Trim().ToUpper().Equals("PUBLICADO"))
            {
                diasDemora = System.Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PublicadoDemoraMail"]);
                fechaNotif = DateTime.Now.AddDays(diasDemora);
                
                switch (TipoNotificacion)
                {
                    case "PublicIntDatosCompletos":
                        sendMail(mailToNotif, "este es el body del mail de [PublicIntDatosCompletos] para el material número [" + IdMaterial.ToString() + "] y el estado [Publicado Interior] con fecha del [" + fechaNotif.ToString("dd/MM/yyyy") + "]", "este es el asunto del mail");
                        new NotificacionesManager().addNotificacionWorkflow(IdMaterial, fechaNotif, TipoNotificacion, "Publicado_Interior", 0);
                        
                        break;

                    case "PublicIntFaltanDatos":

                        sendMail(mailToNotif, "este es el body del mail de [PublicIntFaltanDatos] para el material número [" + IdMaterial.ToString() + "] y el estado [Publicado Interior] con fecha del [" + fechaNotif.ToString("dd/MM/yyyy") + "]", "este es el asunto del mail");
                        new NotificacionesManager().addNotificacionWorkflow(IdMaterial, fechaNotif, TipoNotificacion, "Publicado_Interior", 0);
                        break;

                }
            }
            if (estado.Trim().ToUpper().Equals("REGISTRAR"))
            {
                switch (TipoNotificacion)
                {
                    case "RegistPrimerAviso":
                        diasDemora = System.Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["RegistrarDemoraMailInicial"]);
                        fechaNotif = DateTime.Now.AddDays(diasDemora);
                        new NotificacionesManager().addNotificacionWorkflow(IdMaterial, fechaNotif, TipoNotificacion, "Registrar", 0);
                        sendMail(mailToNotif, "este es el body del mail de [RegistPrimerAviso] para el material número [" + IdMaterial.ToString() + "] y el estado [" + estado + "] con fecha del [" + fechaNotif.ToString("dd/MM/yyyy") + "]", "este es el asunto del mail");
                        break;

                    case "RegistBajaMaterial":
                        diasDemora = System.Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["RegistrarBajaMaterial"]);
                        fechaNotif = DateTime.Now.AddDays(diasDemora);
                        new NotificacionesManager().addNotificacionWorkflow(IdMaterial, fechaNotif, TipoNotificacion, "Registrar", 0);
                        sendMail(mailToNotif, "este es el body del mail de [RegistBajaMaterial] para el material número [" + IdMaterial.ToString() + "] y el estado [" + estado + "] con fecha del [" + fechaNotif.ToString("dd/MM/yyyy") + "]", "este es el asunto del mail");
                        break;

                    case "RegistMaterialPublicado":
                        MaterialAcademico ma = new MaterialAcademico();
                        ma = (new MaterialAcademicoManager()).Get(IdMaterial);
                        if (ma.Comercializable != null && ma.Comercializable == true)
                        {
                            diasDemora = System.Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["RegistMaterialVendible"]);
                            fechaNotif = DateTime.Now.AddDays(diasDemora);
                            new NotificacionesManager().addNotificacionWorkflow(IdMaterial, fechaNotif, "RegistMaterialVendible", "Registrar", 0);
                            sendMail(mailToNotif, "este es el body del mail de [RegistMaterialVendible] para el material número [" + IdMaterial.ToString() + "] y el estado [" + estado + "] con fecha del [" + fechaNotif.ToString("dd/MM/yyyy") + "]", "este es el asunto del mail");
                        }
                        else
                        {
                            diasDemora = System.Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["RegistMaterialPublicado"]);
                            fechaNotif = DateTime.Now.AddDays(diasDemora);
                            new NotificacionesManager().addNotificacionWorkflow(IdMaterial, fechaNotif, "RegistMaterialPublicado", "Registrar", 0);
                            sendMail(mailToNotif, "este es el body del mail de [RegistMaterialPublicado] para el material número [" + IdMaterial.ToString() + "] y el estado [" + estado + "] con fecha del [" + fechaNotif.ToString("dd/MM/yyyy") + "]", "este es el asunto del mail");
                        }
                        break;

                }
            }
        }

        [WebMethod]
        public string PublicVencidoEtapaUno(int IdMaterial)
        {
            string retorno = string.Empty;
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);

            DateTime fechaAhora = new DateTime();
            fechaAhora = DateTime.Now;
            DateTime fechaExpira = new DateTime();
            int diasVencimiento = System.Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["PublicadoIntDiasVencim"]);

            if (ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado_Interior)
            {
                if (ma.FechaLlegadaPubManual == null)
                {
                    fechaExpira = ma.FechaCambioEstado.Value;
                    fechaExpira = fechaExpira.AddDays(diasVencimiento);
                    if (fechaAhora > fechaExpira)
                        retorno = "SI";
                    else
                        retorno = "NO";
                }
                else
                {
                    fechaExpira = ma.FechaLlegadaPubManual.Value;
                    fechaExpira = fechaExpira.AddDays(diasVencimiento);
                    if (fechaAhora > fechaExpira)
                        retorno = "SI";
                    else
                        retorno = "NO";
                }
            }
            return retorno;
        }

        [WebMethod]
        public string PublicadoDatosCompletos(int IdMaterial)
        {
            string retorno = string.Empty;
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);

            if (ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado_Interior)
            {
                if (ma.DocumentoPDF != null) {
                    retorno = "SI";
                }
                    else {
                    retorno="NO";}
                               
            }
            return retorno;
        }

        [WebMethod]
        public string PublicadoDetenerProceso(int IdMaterial)
        {
            string retorno = string.Empty;
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);

            if (ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Registrar || ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado || ma.Activo == false)
                retorno = "SI";
            else
                retorno = "NO";

            return retorno;
        }

        [WebMethod]
        public string PublicVencidoEtapaDos(int IdMaterial)
        {
            string retorno = string.Empty;
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);

            DateTime fechaAhora = new DateTime();
            fechaAhora = DateTime.Now;
            DateTime fechaExpira = new DateTime();
            int diasVencimiento = System.Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["PublicadoIntDiasVencim"]);
            int diasVencimientoExtra = System.Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["PublicadoIntDiasExtra"]);

            if (ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado_Interior)
            {
                if (ma.FechaLlegadaPubManual == null)
                {
                    fechaExpira = ma.FechaCambioEstado.Value;
                    fechaExpira = fechaExpira.AddDays(diasVencimiento + diasVencimientoExtra);
                    if (fechaAhora > fechaExpira)
                        retorno = "SI";
                    else
                        retorno = "NO";
                }
                else
                {
                    fechaExpira = ma.FechaLlegadaPubManual.Value;
                    fechaExpira = fechaExpira.AddDays(diasVencimiento + diasVencimientoExtra);
                    if (fechaAhora > fechaExpira)
                        retorno = "SI";
                    else
                        retorno = "NO";
                }
            }
            return retorno;
        }

        [WebMethod]
        public string RegistrarVencidoEtapaUno(int IdMaterial)
        {
            string retorno = string.Empty;
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);

            DateTime fechaAhora = new DateTime();
            fechaAhora = DateTime.Now;
            DateTime fechaExpira = new DateTime();
            int diasVencimiento = System.Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["RegistrarDiasVencim"]);

            if (ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Registrar)
            {
                if (ma.FechaLlegadaRegManual == null)
                {
                    fechaExpira = ma.FechaCambioEstado.Value;
                    fechaExpira = fechaExpira.AddDays(diasVencimiento);
                    if (fechaAhora > fechaExpira)
                        retorno = "SI";
                    else
                        retorno = "NO";
                }
                else
                {
                    fechaExpira = ma.FechaLlegadaRegManual.Value;
                    fechaExpira = fechaExpira.AddDays(diasVencimiento);
                    if (fechaAhora > fechaExpira)
                        retorno = "SI";
                    else
                        retorno = "NO";
                }
            }
            return retorno;
        }

        [WebMethod]
        public string RegistrarDatosCompletos(int IdMaterial)
        {
            string retorno = string.Empty;
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);

            if (ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Registrar)
            {
                bool contratosRecibidos = false;
                if (ma.Autorias != null && ma.Autorias.Count > 0)
                {
                    int cantidadFirmas = 0;
                    foreach (Autoria au in ma.Autorias.Where(A => A.Mencion == "Autor" || A.Mencion == "CoAutor").ToList())
                    {
                        if (au.ContratoFirmadoCheckPI != null && au.ContratoFirmadoCheckPI.Value == true)
                        {
                            cantidadFirmas++;
                        }
                    }
                    if (cantidadFirmas == ma.Autorias.Where(A => A.Mencion == "Autor" || A.Mencion == "CoAutor").Count())
                        contratosRecibidos = true;
                }

                if (((ma.AutorizacionEmpresaPI == null) || (ma.AutorizacionEmpresaPI != null && ma.AutorizacionEmpresaPI.Value == true)) && (ma.ISBN != null && ma.ISBN.Trim() != string.Empty) && (ma.ResguardoTitulo != null && ma.ResguardoTitulo.Value == true) && (contratosRecibidos))
                {
                    retorno = "SI";
                }
                else
                {
                    retorno = "NO";
                }


            }
            return retorno;
        }

        [WebMethod]
        public string RegistrarDetenerProceso(int IdMaterial)
        {
            string retorno = string.Empty;
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);

            if (ma.IdEstado == (int)Lumini.BusinessLogic.Enumeraciones.EnumEstadosDeProcesos.Estados.Publicado  || ma.Activo == false)
                retorno = "SI";
            else
                retorno = "NO";

            return retorno;
        }

        [WebMethod]
        public void InactivarMaterial(int IdMaterial, string contextoPublicacion, string parentFolderId)
        {
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);
            ma.Activo = false;

            string usuarioUpdateMA = System.Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["usuarioUpdateMA"]);
            (new MaterialAcademicoManager()).Update(ma, usuarioUpdateMA, usuarioUpdateMA);

            Lumini.BPM.Manager.InactivarMaterialWorkflow(contextoPublicacion, parentFolderId);
        }

        [WebMethod]
        public void RegistrarMaterial(int IdMaterial, string parentFolderId)
        {
            MaterialAcademico ma = new MaterialAcademico();
            ma = (new MaterialAcademicoManager()).Get(IdMaterial);
            TipoMaterial _TM_Ent = (new TipoMaterialManager()).Get(ma.IdTipoMaterial);


            bool _requiereRegistracion = (!(new TipoMaterialManager()).CedeDerechos(_TM_Ent.Id).Equals(EmunAmbitosTipoMaterial.No));
            string usuarioUpdateMA = System.Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["usuarioUpdateMA"]);
            Lumini.BPM.Manager.CambiarEstadoWorkflow("Registrar", parentFolderId, _requiereRegistracion);  
        }

        [WebMethod]
        public void PublicarMaterial(int IdMaterial, string parentFolderId)
        {
            string usuarioUpdateMA = System.Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["usuarioUpdateMA"]);
            Lumini.BPM.Manager.CambiarEstadoWorkflow("PublicadoExterior", parentFolderId, false);            
        }

        /// <summary>
        /// Envia el mail
        /// </summary>
        /// <param name="url"></param>
        /// <param name="mailto"></param>
        /// <param name="iddrm"></param>
        /// <param name="body"></param>
        private void sendMail(string mailto, string body, string subject)
        {
            MailMessage _mail = new MailMessage();
            if (mailto.Contains("|"))
            {
                string[] mailCollection = mailto.Split('|');
                foreach (string mail in mailCollection)
                    _mail.To.Add((new MailAddress(mail)));
            }
            else
                _mail.To.Add((new MailAddress(mailto)));


            string mailfrom = System.Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["workflowMailFrom"]);

            _mail.From = new MailAddress(mailfrom);
            _mail.Subject = subject;
            _mail.IsBodyHtml = true;
            _mail.Body = body;

            SmtpClient _send = new SmtpClient();
            _send.Send(_mail);
        }
    }
}
