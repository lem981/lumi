using System;
using System.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceProcess;
using System.IO;
using System.Transactions;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using System.Net.Mail;
using System.Windows.Forms;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using Lumini.Common;
using System.Text.RegularExpressions;

namespace Notificaciones
{
    partial class NotificacionesManager : ServiceBase
    {
        string _valorUltimoError        = string.Empty;
        DateTime _ultimoLog             = new DateTime();
        DateTime _ultimaEjecucion       = new DateTime();
        DateTime _ultimaNotificacion    = new DateTime();
        NotifyIcon _iconoTray           = new NotifyIcon();
        private DrmManager drmmanager   = new DrmManager();
        private System.Timers.Timer tm_spleep;
        private System.Timers.Timer tm_spleep_MailMantenimiento;

        public NotificacionesManager()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //Notificaciones por mail a mantenimiento
            _ultimaNotificacion = DateTime.Now.AddSeconds(-5);
            this.tm_spleep_MailMantenimiento = new System.Timers.Timer();
            this.tm_spleep_MailMantenimiento.Interval = 5000;
            this.tm_spleep_MailMantenimiento.Elapsed += new System.Timers.ElapsedEventHandler(this.tm_spleepMantenimiento_Elapsed);
            tm_spleep_MailMantenimiento.Start();

            this.tm_spleep = new System.Timers.Timer();
            this.tm_spleep.Interval = 1000;
            this.tm_spleep.Elapsed += new System.Timers.ElapsedEventHandler(this.tm_spleep_Elapsed);
            tm_spleep.Start();
            log("Start");
        }

        protected override void OnStop()
        {
            tm_spleep.Stop();
            tm_spleep_MailMantenimiento.Stop();
            log("Stop");

            //se notifica a soporte de la detencion del servicio.
            NotificarMantenimiento();
        }

        protected override void OnPause()
        {
            log("Pause");
        }

        void tm_spleep_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if(this.tm_spleep.Interval == 1000)
                this.tm_spleep.Interval = ((int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL)) * 60) * 1000);
           
            try
            {
                ActualizarOPN();
            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            finally
            { }


            try
            {
               // NotificarDRM();
            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            finally
            { }

            try
            {
               // NotificacionesDRMManual();
            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            finally
            { }

            try
            {
                NotificarRecuperoDePassword();
            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            finally
            { }

            try
            {
                NotificarAprobacionesUsuariosPublishing();
            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            finally
            { }
        }



        void tm_spleepMantenimiento_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (this.tm_spleep_MailMantenimiento.Interval == 5000)
                this.tm_spleep_MailMantenimiento.Interval = ((int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL_MAIL)) * 60) * 1000);

            try
            {
                NotificarMantenimiento();
            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            finally
            { }
        }


        #region <Notificaciones>

        void NotificarMantenimiento()
        {
           
            string message      = GetNotificacionesPendientes();

            _ultimaNotificacion = DateTime.Now;
            if (message == String.Empty)
                return;

            try
            {
                sendMail(GetConfigValue(ConfiguracionKey.MAIL_NOTIFICACION), message, GetConfigValue(ConfiguracionKey.ASUNTO_NOTIFICACION));
            }
            catch (Exception ex)
            {
                log("Método: NotificarMantenimiento - Error: Error en el envío de mail a Mantenimiento. Excepción: " + ex.Message);
                return;
            }
        }


        /// <summary>
        /// Realiza las notificacons para el drm manual
        /// </summary>
        void NotificacionesDRMManual()
        {
          
            DataTable _Usuarios = (new Lumini.BusinessLogic.NotificacionesManager()).GetUsuarioCPGDNotificaciones().Tables[0];
            foreach (DataRow row in _Usuarios.Rows)
            {
                try
                {
                    DataTable _nByUser = (new Lumini.BusinessLogic.NotificacionesManager()).GetNotificacionesByUserCPGD(int.Parse(row[0].ToString())).Tables[0];
                    DataTable _nListOPN = (new Lumini.BusinessLogic.NotificacionesManager()).GetLitsaOPNUserCPGD(int.Parse(row[0].ToString())).Tables[0];

                    if (_nListOPN.Rows.Count < _nByUser.Rows.Count)
                        break;

                    string _user = string.Empty;
                    string _pass = string.Empty;
                    string _userName = string.Empty;
                    string URL = string.Empty;
                    List<Lumini.BusinessEntities.Notificaciones> _lNotificaciones = new List<Lumini.BusinessEntities.Notificaciones>();

                    foreach (DataRow _row in _nByUser.Rows)
                    {
                        URL += string.Format("<tr><td align=\"center\"><a href=\"{0}{1}\" title=\"Alternativa 1 - (Adobe Flash Player)\" style=\"border:0px;\"><img class=\"iconoFlash\" src=\"{2}\"/></a><a href=\"{3}{4}\" title=\"Alternativa 2 - (FileOpen Plugin)\" style=\"border:0px;\"><img class=\"iconoViewer\" src=\"{5}\"/></a><div><a href=\"{0}{1}\" style=\"font-size:10px;font-family:verdana;\" title=\"Alternativa 1\">Alt1</a>&nbsp;<a href=\"{3}{4}\" style=\"font-size:10px;font-family:verdana;\" title=\"Alternativa 2\">Alt2</a></div></td><td valign=\"Top\">{6}</td>", GetConfigValue(ConfiguracionKey.URL_FLASH), _row["idDRM"].ToString(), GetConfigValue(ConfiguracionKey.PATH_IMG_FLASH), GetConfigValue(ConfiguracionKey.URL_VIEWER), _row["idDRM"].ToString(), GetConfigValue(ConfiguracionKey.PATH_IMG_VIEWER), _row["Titulo"].ToString());
                        URL += string.Format("<td valign=\"Top\"><p style=\"text-align:Center;\" class=\"grd-datos\">{0}</p></td>", _row["Copias"].ToString());
                        URL += "<td valign=\"Top\"><p style=\"text-align:Center;\" class=\"grd-datos\">Sin L&iacute;mite</p></td>";
                        URL += string.Format("<td valign=\"Top\"><p style=\"text-align:Center;\" class=\"grd-datos\">{0}</td></tr>", DateTime.Parse(_row["vto"].ToString()).ToString("dd/MM/yyyy"));
                        URL += "<tr><td colspan=\"4\" valign=\"Center\"><HR style=\"color:Gray; height:1px;\"/></td></tr>";

                        //_user = _row["email"].ToString();
                        _user = _row["loggin"].ToString();
                        _pass = _row["DrmPassword"].ToString();
                        _userName = _row["UserName"].ToString();

                        Lumini.BusinessEntities.Notificaciones _entity = (new Lumini.BusinessLogic.NotificacionesManager()).Get(int.Parse(_row["id"].ToString()));
                        _entity.Enviado = true;
                        _entity.FechaEnvio = DateTime.Now;
                        _lNotificaciones.Add(_entity);
                    }

                    //Envia los mails
                    if (_nByUser.Rows.Count > 0)
                    {
                        try
                        {
                            //Envío el mail
                            sendMail(URL, _nByUser.Rows[0]["email"].ToString(), GetBodyDRMmanual(URL, _user, _pass, _userName), GetConfigValue(ConfiguracionKey.MAIL_SUBJECT_DRM_MANUAL), false);
                        }
                        catch (Exception ex)
                        {
                            //Si falla, envío un mail avisando que no se pudo entregar el material, y logueo el error
                            log("Falló el envío de material académico. " + "------->  EmailTo: [" + _nByUser.Rows[0]["email"].ToString() + "]  --------> ErrorMessage: [" + ex.Message + "]");
                            sendMail(GetConfigValue(ConfiguracionKey.MAIL_ENVIO_FALLIDO), GetBodyEnvioFallido(URL, _nByUser.Rows[0]["Nombre"].ToString(), _nByUser.Rows[0]["Apellido"].ToString(), "Programa: " + _nByUser.Rows[0]["Programa"].ToString(), "Año: " + _nByUser.Rows[0]["Anio"].ToString()), GetConfigValue(ConfiguracionKey.ASUNTO_ENVIO_FALLIDO) + "[" + _nByUser.Rows[0]["email"].ToString() + "]");
                        }

                        //Marca los notificaciones como enviadas
                        foreach (Lumini.BusinessEntities.Notificaciones _n in _lNotificaciones)
                            (new Lumini.BusinessLogic.NotificacionesManager()).Update(_n);
                    }
                }
                catch (Exception exception)
                {
                    log("Método: NotificacionesDRMManual - Error: Falló el procesamiento del usuaroCPGD: " + row[0].ToString()
                        + " - Excepción: " + exception.Message);
                }
            }
        }


        /// <summary>
        /// Realiza las notificaciones para el drm
        /// </summary>
        void NotificarDRM()
        {
            //Obtener lista notificaciones pendientes                 
            var _rUser = from n in (new Lumini.BusinessLogic.NotificacionesManager()).GetList()
                         join drm in (new DrmManager()).GetList() on n.Id_DRM equals drm.idDRM
                         join pd in (new PedidoIAEPDetalleManager()).GetList() on drm.idPedidoDetallePublishing equals pd.Id
                         join p in (new PedidoIAEPublishingManager()).GetList() on pd.IdPedidoIAEPublishing equals p.Id
                         where n.Enviado == false //&& n.ActualizarOPN == false
                         group p by p.Id into g
                         select new { usuarioid = g.Key };


            if (!_rUser.Any())
                return;

            string _user = string.Empty;
            string _pass = string.Empty;
            string _userName = string.Empty;

            for (int u = 0; u < _rUser.Count(); u++)
            {
                var _result = from p in (new PedidoIAEPublishingManager()).GetList()
                              join pd in (new PedidoIAEPDetalleManager()).GetList() on p.Id equals pd.IdPedidoIAEPublishing
                              join drm in (new DrmManager()).GetList() on pd.Id equals drm.idPedidoDetallePublishing
                              join us in (new UsuarioIAEPublishingManager()).GetList() on drm.idUsuarioPublishing equals us.Id
                              join n in (new Lumini.BusinessLogic.NotificacionesManager()).GetList() on drm.idDRM equals n.Id_DRM
                              join t in (new Lumini.BusinessLogic.TipoUsuarioManager()).GetList() on us.IdTipoUsuario equals t.Id
                              where p.Id == _rUser.ElementAt(u).usuarioid && us.Id == p.IdUsuarioIAEP && n.Enviado == false
                              select new { id = n.Id, drm.idUsuarioPublishing, n.Id_DRM, copias = drm.CantidadCopiasPermitidas, vto = drm.FechaLimite, us.UsuarioEmail, drm.Titulo, drm.DrmPassword, drm.UsuarioLogin, UserName = string.Format("{0} {1}", us.UsuarioNombre, us.UsuarioApellido), us.UsuarioNombre, us.UsuarioApellido, t.Descripcion };

                var _resultOPN = from p in (new PedidoIAEPublishingManager()).GetList()
                                 join pd in (new PedidoIAEPDetalleManager()).GetList() on p.Id equals pd.IdPedidoIAEPublishing
                                 join drm in (new DrmManager()).GetList() on pd.Id equals drm.idPedidoDetallePublishing
                                 join us in (new UsuarioIAEPublishingManager()).GetList() on drm.idUsuarioPublishing equals us.Id
                                 join n in (new Lumini.BusinessLogic.NotificacionesManager()).GetList() on drm.idDRM equals n.Id_DRM
                                 join t in (new Lumini.BusinessLogic.TipoUsuarioManager()).GetList() on us.IdTipoUsuario equals t.Id
                                 where p.Id == _rUser.ElementAt(u).usuarioid && us.Id == p.IdUsuarioIAEP && n.ActualizarOPN == false && (n.Enviado == true || n.Enviado == false)
                                 select new { id = n.Id, drm.idUsuarioPublishing, n.Id_DRM, copias = drm.CantidadCopiasPermitidas, vto = drm.FechaLimite, us.UsuarioEmail, drm.Titulo, drm.DrmPassword, drm.UsuarioLogin, UserName = string.Format("{0} {1}", us.UsuarioNombre, us.UsuarioApellido), us.UsuarioNombre, us.UsuarioApellido, t.Descripcion };

                if (_resultOPN.Count() < _result.Count())
                    break;

                List<Lumini.BusinessEntities.Notificaciones> _lNotificaciones = new List<Lumini.BusinessEntities.Notificaciones>();

                string URL = string.Empty;
                for (int i = 0; i < _result.Count(); i++)
                {
                    URL += string.Format("<tr><td align=\"center\"><a href=\"{0}{1}\" title=\"Alternativa 1 - (Adobe Flash Player)\" style=\"border:0px;\"><img class=\"iconoFlash\" src=\"{2}\"/></a><a href=\"{3}{4}\" title=\"Alternativa 2 - (FileOpen Plugin)\" style=\"border:0px;\"><img class=\"iconoViewer\" src=\"{5}\"/></a><div><a href=\"{0}{1}\" style=\"font-size:10px;font-family:verdana;\" title=\"Alternativa 1\">Alt1</a>&nbsp;<a href=\"{3}{4}\" style=\"font-size:10px;font-family:verdana;\" title=\"Alternativa 2\">Alt2</a></div></td><td valign=\"Top\">{6}</td>", GetConfigValue(ConfiguracionKey.URL_FLASH), _result.ElementAt(i).Id_DRM, GetConfigValue(ConfiguracionKey.PATH_IMG_FLASH), GetConfigValue(ConfiguracionKey.URL_VIEWER), _result.ElementAt(i).Id_DRM, GetConfigValue(ConfiguracionKey.PATH_IMG_VIEWER), _result.ElementAt(i).Titulo);
                    URL += string.Format("<td valign=\"Top\"><p style=\"text-align:Center;\" class=\"grd-datos\">{0}</p></td>", _result.ElementAt(i).copias.ToString());
                    URL += "<td valign=\"Top\"><p style=\"text-align:Center;\" class=\"grd-datos\">Sin L&iacute;mite</p></td>";
                    URL += string.Format("<td valign=\"Top\"><p style=\"text-align:Center;\" class=\"grd-datos\">{0}</td></tr>", _result.ElementAt(i).vto.ToString("dd/MM/yyyy"));
                    URL += "<tr><td colspan=\"4\" valign=\"Center\"><HR style=\"color:Gray; height:1px;\"/></td></tr>";

                    _user = _result.ElementAt(i).UsuarioLogin;
                    _pass = _result.ElementAt(i).DrmPassword;
                    _userName = _result.ElementAt(i).UserName;

                    Lumini.BusinessEntities.Notificaciones _entity = (new Lumini.BusinessLogic.NotificacionesManager()).Get(_result.ElementAt(i).id);
                    _entity.Enviado = true;
                    _entity.FechaEnvio = DateTime.Now;
                    _lNotificaciones.Add(_entity);
                }

                try
                {
                    //Envia los mails
                    sendMail(URL, _result.ElementAt(0).UsuarioEmail, GetBodyDRM(URL, _user, _pass, _userName), GetConfigValue(ConfiguracionKey.MAIL_SUBJECT_DRM), false);
                }
                catch (Exception ex)
                {
                    //Si falla, envío un mail avisando que no se pudo entregar el material, y logueo el error
                    log("Falló el envío de material académico desde Publishing. " + "------->  EmailTo: [" + _result.ElementAt(0).UsuarioEmail + "] ");
                    sendMail(GetConfigValue(ConfiguracionKey.MAIL_ENVIO_FALLIDO), GetBodyEnvioFallido(URL, _result.ElementAt(0).UsuarioNombre, _result.ElementAt(0).UsuarioApellido, "Tipo Usuario: " + _result.ElementAt(0).Descripcion, "Login: " + _result.ElementAt(0).UsuarioLogin), GetConfigValue(ConfiguracionKey.ASUNTO_ENVIO_FALLIDO) + "[" + _result.ElementAt(0).UsuarioEmail + "]");
                }

                //Marca los notificaciones como enviadas
                foreach (Lumini.BusinessEntities.Notificaciones _n in _lNotificaciones)
                    (new Lumini.BusinessLogic.NotificacionesManager()).Update(_n);
            }
        }


        /// <summary>
        /// Notifica los recupero de claves
        /// </summary>
        void NotificarRecuperoDePassword()
        {
            var notificacionesRecupero = (new Lumini.BusinessLogic.NotificacionesManager()).GetRecuperacionPassword();
            foreach (var notificar in notificacionesRecupero)
            {
                try
                {
                    sendMail(string.Empty, notificar.Email_Recupero_Password, GetBodyRecupero(notificar), GetConfigValue(ConfiguracionKey.MAIL_SUBJECT_REC_PASS), false);
                    notificar.Enviado = true;
                    (new Lumini.BusinessLogic.NotificacionesManager()).Update(notificar);
                }
                catch (Exception ex)
                {
                    log("Método: NotificarRecuperoDePassword. - Error: Error al procesar la notificación con Id: " 
                        + notificar.Id + " y IdDRM: " + notificar.Id_DRM + "Excepción: " + ex.Message);
                }
            }
        }




        /// <summary>
        /// Envia el mail
        /// </summary>
        /// <param name="url"></param>
        /// <param name="mailto"></param>
        /// <param name="iddrm"></param>
        /// <param name="body"></param>
        void sendMail(string url, string mailto, string body, string subject, bool sendCCO,bool isMaterialDigital)
        {
            MailMessage _mail = new MailMessage();
            _mail.To.Add((new MailAddress(mailto)));

            //TODO: descomentar estas lineas 
            //if (sendCCO)
            //    _mail.Bcc.Add((new MailAddress(GetConfigValue(ConfiguracionKey.CCO))));

            _mail.From = isMaterialDigital
                ? new MailAddress(GetConfigValue(ConfiguracionKey.MAIL_FROM_MATERIALDIGITAL), GetConfigValue(ConfiguracionKey.MAIL_FROM_MDIGITAL_DISPLAY_NAME))
                : new MailAddress(GetConfigValue(ConfiguracionKey.MAIL_FROM), GetConfigValue(ConfiguracionKey.MAIL_FROM_DISPLAY_NAME));

            _mail.Subject = subject;
            _mail.IsBodyHtml = true;
            _mail.Body = body;
            

            SmtpClient _send = new SmtpClient();
            _send.Send(_mail);
        }

        /// <summary>
        /// Envia el mail
        /// </summary>
        /// <param name="url"></param>
        /// <param name="mailto"></param>
        /// <param name="iddrm"></param>
        /// <param name="body"></param>
        void sendMail(string url, string mailto, string body, string subject, bool isMaterialDigital)
        {
            sendMail(url, mailto, body, subject, true,isMaterialDigital);
        }

        /// <summary>
        /// Envia el mail
        /// </summary>
        /// <param name="url"></param>
        /// <param name="mailto"></param>
        /// <param name="iddrm"></param>
        /// <param name="body"></param>
        void sendMail(string mailto, string body, string subject)
        {
            MailMessage _mail = new MailMessage();
            string[] mailsTo = mailto.Split('|');
            foreach (string mail in mailsTo)
            {
                _mail.To.Add((new MailAddress(mail)));
            }
            _mail.From = new MailAddress(GetConfigValue(ConfiguracionKey.MAIL_FROM), GetConfigValue(ConfiguracionKey.MAIL_FROM_DISPLAY_NAME));
            _mail.Subject = subject;
            _mail.IsBodyHtml = true;
            _mail.Body = body;

            SmtpClient _send = new SmtpClient();
            _send.Send(_mail);
        }

        /// <summary>
        /// Arma el body del mensaje
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        string GetBodyDRM(string url, string usuario, string password, string userName)
        {
            string _body = string.Empty;

            StreamReader _reader = new StreamReader(string.Format("{0}\\Body.txt", GetConfigValue(ConfiguracionKey.PATH_PLANTILLAS)));
            string _linea;
            while ((_linea = _reader.ReadLine()) != null)
                _body += _linea;

            _reader.Close();

            _body = _body.Replace("{urldoc}", url);
            _body = _body.Replace("{user}", usuario);
            _body = _body.Replace("{pass}", password);
            _body = _body.Replace("{NameSurName}", userName);

            return _body;
        }

        /// <summary>
        /// Arma el body del mensaje
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        string GetBodyDRMmanual(string url, string usuario, string password, string userName)
        {
            string _body = string.Empty;

            StreamReader _reader = new StreamReader(string.Format("{0}\\Bodymanual.txt", GetConfigValue(ConfiguracionKey.PATH_PLANTILLAS)));
            string _linea;
            while ((_linea = _reader.ReadLine()) != null)
                _body += _linea;

            _reader.Close();

            _body = _body.Replace("{urldoc}", url);
            _body = _body.Replace("{user}", usuario);
            _body = _body.Replace("{pass}", password);
            _body = _body.Replace("{NameSurName}", userName);

            return _body;
        }

        string GetBodyEnvioFallido(string materiales, string nombre, string apellido, string datoOpciona1, string datoOpciona2)
        {
            string _body = string.Empty;
            _body += "<span>Nombre: " + nombre + "</span><br />";
            _body += "<span>Apellido: " + apellido + "</span><br />";
            _body += "<span>" + datoOpciona1 + "</span><br />";
            _body += "<span>" + datoOpciona2 + "</span><br />";

            _body += "<br /><br />";

            _body += "<table>";
            _body += materiales;
            _body += "</table>";
            return _body;
        }

        /// <summary>
        /// Retorno el body para la notificacion de recuperacion de password
        /// </summary>
        /// <param name="objec"></param>
        /// <returns></returns>
        string GetBodyRecupero(Lumini.BusinessEntities.Notificaciones objec)
        {
            string _body = string.Empty;

            StreamReader _reader = new StreamReader(string.Format("{0}\\BodyRec.txt", GetConfigValue(ConfiguracionKey.PATH_PLANTILLAS)));
            string _linea;
            while ((_linea = _reader.ReadLine()) != null)
                _body += _linea;

            _reader.Close();

            var _user = from u in (new UsuarioIAEPublishingManager()).GetList()
                        where u.UsuarioEmail == objec.Email_Recupero_Password
                        select (new UsuarioIAEPublishingManager()).Get(u.Id);

            foreach (UsuarioIAEPublishing uIae in _user)
            {
                _body = _body.Replace("{user}", uIae.UsuarioLogin);
                _body = _body.Replace("{pass}", uIae.UsuarioPassword);
            }


            return _body;
        }

        /// <summary>
        /// Retorna el body para la notificación de aprobación de usuarios
        /// </summary>
        /// <param name="usuarioDatos"></param>
        /// <param name="tipoUsuarioDescripcion"></param>
        /// <returns></returns>
        string GetBodyNotificacionUsuario(object usuarioDatos, string tipoUsuarioDescripcion)
        {
            string _body = string.Empty;

            StreamReader _reader = new StreamReader(string.Format("{0}\\BodyNuser.txt", GetConfigValue(ConfiguracionKey.PATH_PLANTILLAS)));
            string _linea;
            while ((_linea = _reader.ReadLine()) != null)
                _body += _linea;

            _reader.Close();

            //Remplaza las variables                        
            _body = _body.Replace("{nuser}", usuarioDatos.ToString());
            _body = _body.Replace("{ntipo}", tipoUsuarioDescripcion.ToString());


            return _body;
        }

        /// <summary>
        /// Enumera las key del webConfig
        /// </summary>
        enum ConfiguracionKey
        {
            INTERVAL,
            INTERVAL_MAIL,
            INTERVAL_LOG,
            PATH_LOG,
            LOG_PATH,
            URL_FLASH,
            URL_VIEWER,
            PATH_IMG_VIEWER,
            PATH_IMG_FLASH,
            MAIL_SUBJECT_DRM,
            MAIL_FROM,
            MAIL_FROM_DISPLAY_NAME,
            PATH_PLANTILLAS,
            BODY_ENCABEZADO,
            CCO,
            MAIL_SUBJECT_REC_PASS,
            MAILTO_NUSER,
            ASUNTO_NUSER,
            MAIL_ENVIO_FALLIDO,
            ASUNTO_ENVIO_FALLIDO,
            MAIL_FROM_MATERIALDIGITAL,
            MAIL_FROM_MDIGITAL_DISPLAY_NAME,
            MAIL_SUBJECT_DRM_MANUAL,
            LAST_NOTIFICACION,
            LAST_NOTIFICACION_OPN,
            MAIL_NOTIFICACION,
            ASUNTO_NOTIFICACION
        }

        

        /// <summary>
        /// Registra el mensage en el archivo log
        /// </summary>
        /// <param name="message"></param>
        void log(string message)
        {
            /*
            if (_valorUltimoError.Equals(message) && (DateTime.Now - _ultimoLog).Minutes < int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL_LOG)))
                return;
            */

            _valorUltimoError = message;
            _ultimoLog = DateTime.Now;

            string LOG_PATH = GetConfigValue(ConfiguracionKey.PATH_LOG);
            message = string.Format("[Fecha Hora:{0}]\nMessage:{1}\n", DateTime.Now.ToString(), message);
            if (File.Exists(LOG_PATH))
            {
                StreamReader _stRead = new StreamReader(LOG_PATH);
                IList<string> _str = new List<string>();
                string _linea;
                while ((_linea = _stRead.ReadLine()) != null)
                    _str.Add(_linea);

                _stRead.Close();

                StreamWriter _writerFile = new StreamWriter(LOG_PATH);
                foreach (string _s in _str)
                    _writerFile.WriteLine(_s);

                _writerFile.WriteLine(message);
                _writerFile.Close();
            }
            else
            {
                TextWriter _sr = new StreamWriter(LOG_PATH);
                _sr.WriteLine(message);
                _sr.Close();
            }

        }


        private string FileNotificaciones()
        {
            try
            {

                string message      = String.Empty;
                string childmessage = String.Empty;
                bool found          = false;
                string LOG_PATH     = GetConfigValue(ConfiguracionKey.PATH_LOG);

                if (File.Exists(LOG_PATH))
                {
                    StreamReader _stRead = new StreamReader(LOG_PATH);
                    IList<string> _str = new List<string>();
                    string _linea;
                    while ((_linea = _stRead.ReadLine()) != null)
                        _str.Add(_linea);

                    _stRead.Close();

                    DateTime dateaux = DateTime.Now;

                    if (_ultimaNotificacion <= dateaux)
                        dateaux = _ultimaNotificacion;

                    foreach (string _s in _str)
                    {
                        if (_s == String.Empty)
                            continue;

                        MatchCollection matches = Regex.Matches(_s, @"(?:\[[^:]+):(\d{2,2}/\d{2,2}/\d{4,4} \d{2,2}:\d{2,2}:\d{2,2} (?:p\.m\.|a\.m\.))\](.*)", RegexOptions.IgnoreCase);

                        if (matches.Count > 0)
                        {
                            if (childmessage != String.Empty)
                            {
                                message += childmessage + "</td></tr>";
                                childmessage = String.Empty;
                            }

                            if (matches[0].Groups[1].Value != String.Empty)
                            {
                                DateTime o;
                                DateTime.TryParse(matches[0].Groups[1].Value, out o);
                                DateTime date = o;

                                if (date <= dateaux)
                                    continue;

                                dateaux          = date;
                                found            = true;
                                message         += "<tr><td>" + date.ToString("dd/MM/yyyy hh:mm:ss tt") + "</td>";
                                childmessage    += " <td>" + matches[0].Groups[2].Value;

                            }
                        }
                        else if (childmessage != String.Empty)
                        {
                            childmessage += _s;
                        }

                    }

                    if (childmessage != String.Empty)
                    {
                        message += childmessage + "</td></tr>";
                        childmessage = String.Empty;
                    }

                    if (!found)
                        return "";
                }

                return message;
            }
            catch (Exception ex)
            {
                log("Método: NotificarMantenimiento - Error: Error al procesar el archivo de logs Noticaciones.txt. Excepción: " + ex.Message);
                return String.Empty;
            }
        }

      

        private string FileOPN()
        {
            try
            {

                string message      = String.Empty;
                string childmessage = String.Empty;
                bool found          = false;
                string LOG_PATH     = GetConfigValue(ConfiguracionKey.LOG_PATH);

                if (File.Exists(LOG_PATH))
                {
                    StreamReader _stRead = new StreamReader(LOG_PATH);
                    IList<string> _str = new List<string>();
                    string _linea;
                    while ((_linea = _stRead.ReadLine()) != null)
                        _str.Add(_linea);

                    _stRead.Close();

                    DateTime dateaux = DateTime.Now;

                    if (_ultimaNotificacion <= dateaux)
                        dateaux = _ultimaNotificacion;

                    foreach (string _s in _str)
                    {
                        if (_s == String.Empty)
                            continue;

                        MatchCollection matches = Regex.Matches(_s, @"<table[^>]*><tr><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><\/tr><tr><td[^>]*>([^<]*)<\/td><td[^>]*>([^<]*)<\/td><td[^>]*>([^<]*)<\/td><td[^>]*>([^<]*)<\/td><td[^>]*>((?:(?!<\/td>))(?:.|\r\n|\n\r|\n|\r|\s|\v)*)<\/td><\/tr><\/table>", RegexOptions.IgnoreCase);

                        if (matches.Count > 0)
                        {
                            if (matches[0].Groups[1].Value != String.Empty)
                            {
                                DateTime o;
                                DateTime.TryParse(matches[0].Groups[2].Value, out o);
                                DateTime date = o;

                                if (date <= dateaux)
                                    continue;

                                message         += "<tr><td>" + date.ToString("dd/MM/yyyy hh:mm:ss tt") + "</td>";
                                childmessage    += " <td>" + matches[0].Groups[3].Value + ": (" + matches[0].Groups[4].Value + ") " + matches[0].Groups[5].Value;
                            }

                            if (childmessage != String.Empty)
                            {
                                message += childmessage + "</td></tr>";
                                childmessage = String.Empty;
                            }
                        }
                        else if (!found)
                        {
                            MatchCollection matchesPart = Regex.Matches(_s, @"<table[^>]*><tr><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><td[^>]*>[^<]*<\/td><\/tr><tr><td[^>]*>([^<]*)<\/td><td[^>]*>([^<]*)<\/td><td[^>]*>([^<]*)<\/td><td[^>]*>([^<]*)<\/td><td[^>]*>((?:(?!<\/td>))(?:.|\r\n|\n\r|\n|\r|\s|\v)*)", RegexOptions.IgnoreCase);
                            if (matchesPart.Count > 0)
                            {
                                if (matchesPart[0].Groups[1].Value != String.Empty)
                                {
                                    DateTime o;
                                    DateTime.TryParse(matchesPart[0].Groups[2].Value, out o);
                                    DateTime date = o;

                                    if (date <= dateaux)
                                        continue;

                                    found       = true;
                                    message     += "<tr><td>" + date.ToString("dd/MM/yyyy hh:mm:ss tt") + "</td>";
                                    childmessage += " <td>" + matchesPart[0].Groups[3].Value + ": (" + matchesPart[0].Groups[4].Value + ") " + matchesPart[0].Groups[5].Value;

                                }
                            }
                        }
                        else
                        {
                            MatchCollection matchesPart2 = Regex.Matches(_s, @"((?:(?!<\/td>))(?:.|\r\n|\n\r|\n|\r|\s|\v)*)<\/td><\/tr><\/table>", RegexOptions.IgnoreCase);
                            if (matchesPart2.Count > 0)
                            {
                                if (matchesPart2[0].Groups[1].Value != String.Empty)
                                {
                                    childmessage    += matchesPart2[0].Groups[1].Value;
                                    found           = false;
                                    message         += childmessage + "</td></tr>";
                                    childmessage    = String.Empty;
                                }
                            }
                            else
                                childmessage += _s;
                        }

                    }

                    if (childmessage != String.Empty)
                    {
                        message += childmessage + "</td></tr>";
                        childmessage = String.Empty;
                    }


                    if (message == String.Empty)
                        return "";
                    
                }

                return message;
            }
            catch (Exception ex)
            {
                log("Método: NotificarMantenimiento - Error: Error al procesar el archivo de logs Opn_Log.htm. Excepción: " + ex.Message);
                return String.Empty;
            }
        }



        /// <summary>
        /// Lee del archivo de log, y notifica a mantenimiento
        /// <return>message de error</return>
        /// </summary>

        string GetNotificacionesPendientes()
        {
            try
            {

                string childmessage = String.Empty;
                string message = "<html><head>  <meta charset='utf-8'></head><style>table {     border-color: #99CCFF;     border-collapse: collapse;  font-family: 'Verdana'; }th {    background-color: #99CCFF;  border: 1px solid #99CCFF;     color: #000000 ;     font-size:10pt;     font-weight: normal;     text-align: left;     padding-left: 6px;  padding-right: 20px;  padding-top: 8px;  padding-bottom: 8px;  } td {     padding: 6px;  font-size:8pt;     border: 1px solid #99CCFF; } span {  margin-top:14pt;  margin-bottom:14pt;  font-size:0.75em;  font-family: 'Verdana';  }</style><body>  <div>   <table border='1'>    <tr>     <th>Fecha</th>     <th>Error</th>   </tr>   ";


                childmessage += FileNotificaciones();
                childmessage += FileOPN();

                if (childmessage == String.Empty)
                    return String.Empty;

                message += childmessage + "<table></div> </body></html>";

                return message;
            }
            catch (Exception ex)
            {
                log("Método: NotificarMantenimiento - Error: Error al procesar la notificación. Excepción: " + ex.Message);
                return String.Empty;
            }

        }

        #endregion <Notifiaciones>

        #region <Actualizacion OPN>

        void ActualizarOPN()
        {
            if (!drmmanager.lockProcess)
                drmmanager.GenerarOPN();
        }

        #endregion <Actualizacion OPN>

        #region < Notificacion Usuario Aprobación >

        /// <summary>
        /// Envia la notificación de los nuevos usuario registrados
        /// que requieren aprobación por parte de publishing
        /// </summary>
        void NotificarAprobacionesUsuariosPublishing()
        {
            foreach (DataRow row in (new NotificarUsuarioPublishingManager()).GetNotificacionesUsuarioPublishing().Rows)
            {
                try
                {
                    int _idNotificacion = int.Parse(row["id"].ToString());
                    string _usuarioDatos = string.Format("{0} {1} {2}", row["PrimerNombre"], row["SegundoNombre"], row["Apellidos"]);
                    string _tipoUsuarioDescripcion = row["TipoUsuarioDescripcion"].ToString();
                    string _mailTo = GetConfigValue(ConfiguracionKey.MAILTO_NUSER);
                    string _asunto = GetConfigValue(ConfiguracionKey.ASUNTO_NUSER);
                    string _body = GetBodyNotificacionUsuario(_usuarioDatos, _tipoUsuarioDescripcion);
                    sendMail(string.Empty, _mailTo, _body, _asunto, false);
                    (new NotificarUsuarioPublishingManager()).ActualizarEnvioNotificacion(_idNotificacion);
                }
                catch (Exception ex)
                {
                    var usuario = string.Format("{0} {1} {2}", row["PrimerNombre"], row["SegundoNombre"], row["Apellidos"]);
                    log("Método: NotificarAprobacionesUsuariosPublishing - Error: Error al procesar la notificación con id "
                           + row["Id"] + " del usuario " + usuario + " Excepción: " + ex.Message);
                }
            }
        }

        #endregion


        #region /*APPCONFIG*/


        string GetConfigValue(ConfiguracionKey key)
        {
            try
            {

                Configuration configuration = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);

                AppSettingsSection App_Section = (AppSettingsSection)configuration.GetSection("appSettings");

                if (App_Section == null)
                    return "";

                KeyValueConfigurationCollection app_settings = App_Section.Settings;

                if (app_settings == null)
                    return "";

                KeyValueConfigurationElement element = app_settings[key.ToString()];

                if (element == null)
                    return "";

                return element.Value;
            }
            catch (ConfigurationErrorsException ex)
            {
                return "";
            }
        }

        static void SetConfigKey(ConfiguracionKey key, string value)
        {
            try
            {
                Configuration configuration                     = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);

                AppSettingsSection App_Section                  = (AppSettingsSection)configuration.GetSection("appSettings");

                if (App_Section == null)
                    return;

                KeyValueConfigurationCollection app_settings    = App_Section.Settings;

                if (app_settings == null)
                    return;

                KeyValueConfigurationElement element            = app_settings[key.ToString()];

                if (element == null)
                    return;
                

                element.Value = value;

                app_settings.Remove(key.ToString());
                app_settings.Add(element);

                configuration.Save();


            }
            catch (ConfigurationErrorsException ex)
            {}
        }

        #endregion
    }
}
