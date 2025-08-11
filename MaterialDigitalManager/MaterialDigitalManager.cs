using MaterialDigitalManager.CampusWebService;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.ServiceProcess;
using System.Text;
using System.Transactions;
namespace MaterialDigitalManager
{
    public partial class MaterialDigitalManager : ServiceBase
    {
        string _valorUltimoError = string.Empty;
        DateTime _ultimoLog = new DateTime();
        private LogManager _logManager = new LogManager();
        private LogDRMManager _logManagerDRM = new LogDRMManager();
        private PacManager _pacManager = new PacManager();
        private ReflectionManager _reflectionManager = new ReflectionManager();
        DateTime? _ultimaNotificacionOperativa = null;
        bool _primeraNotificacionOperativa = false;
        DateTime? _ultimaNotificacionBackoffice = null;
        DateTime? _ultimoProcesoMaterialDigital = null;
        DateTime? _ultimoProcesoDRM = null;
        private System.Timers.Timer tm_spleep;
        private CampusWebServiceClient _campusWebService = new CampusWebServiceClient();

        enum ConfiguracionKey
        {
            INTERVAL,
            INTERVAL_LOG,
            PATH_LOG,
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
            MAIL_FROM_CAMPUSVIRTUAL_DISPLAY_NAME,
            MAIL_FROM_CAMPUSVIRTUAL,
            MAIL_FROM_ENVIO_DRM,
            MAIL_FROM_ENVIO_DRM_DISPLAY_NAME,
            MAIL_SUBJECT_ENVIO_DRM,
            MAIL_REPLY_TO
        }

        void tm_spleep_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (this.tm_spleep.Interval == 1000)
                this.tm_spleep.Interval = ((int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL)) * 60) * 1000);

            Procesar();
        }

        public void Procesar()
        {
            if (!_ultimaNotificacionOperativa.HasValue)
            {
                _ultimaNotificacionOperativa = DateTime.Now;
                _primeraNotificacionOperativa = true;
            }

            #region Proceso de Material Digital

            if (!_ultimoProcesoMaterialDigital.HasValue || _ultimoProcesoMaterialDigital.Value.AddMinutes(Convert.ToInt32(ConfigurationManager.AppSettings["INTERVALO_PROCESO_MAT_DIGITAL"])) <= DateTime.Now)
            {
                _ultimoProcesoMaterialDigital = DateTime.Now;

                try
                {
                    //Método que procesa automáticamante los destinatarios para un envío "Activo" (el módulo está en curso o por cursarse).
                    //Los destinatarios marcados como "enviados" no se tienen en cuenta para las validaciones de password, ADNickName ni
                    //tampoco para verificar el Mail, salvo para eliminarse de un envío, que en este caso es porque lo borran del CRM
                    //entonces el sistema automáticamante lo borra del envío, aunque se encuentre enviado.
                    ProcesarDestinatarios();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    NotificarAprobacionesEnvio();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    MergeDatosEnvio();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    ActualizarEstadoEnvios();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    NotificarDestinatariosEnvioxMateria();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    //Notifica vía mail a los destinatarios del envío de material académico
                    NotificarDestinatariosEnvio();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    NotificarDestinatariosEnvioCampusVirtual();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    NotificarSecretariasEnvio();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    NotificarDestinatariosGCEnvio();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }
            }

            #endregion Proceso de Material Digital

            #region Proceso DRM

            if (!_ultimoProcesoDRM.HasValue || _ultimoProcesoDRM.Value.AddMinutes(Convert.ToInt32(ConfigurationManager.AppSettings["INTERVALO_PROCESO_DRM"])) <= DateTime.Now)
            {
                _ultimoProcesoDRM = DateTime.Now;

                try
                {
                    //DRM
                    NotificarAprobacionesEnvioDRM();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    //DRM
                    ActualizarEstadoEnviosDRM();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    //DRM
                    //Método que procesa automáticamante los destinatarios para un envío "Activo".
                    ProcesarDestinatariosDRM();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }

                try
                {
                    //DRM
                    NotificarDestinatariosEnvioDRM();
                }
                catch (Exception ex)
                {
                    log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
                finally
                { }
            }

            #endregion Proceso DRM
        }

        protected override void OnStart(string[] args)
        {
            this.tm_spleep = new System.Timers.Timer();
            this.tm_spleep.Interval = 1000;
            this.tm_spleep.Elapsed += new System.Timers.ElapsedEventHandler(this.tm_spleep_Elapsed);
            tm_spleep.Start();
            log("Start");
        }

        public void OnDebug()
        {
            Procesar();
        }

        protected override void OnStop()
        {
            tm_spleep.Stop();
            log("Stop");
        }

        protected override void OnPause()
        {
            log("Pause");
        }

        public MaterialDigitalManager()
        {
            InitializeComponent();
        }

        #region private methods

        /// <summary>
        /// Retorna 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        string GetConfigValue(ConfiguracionKey value)
        {
            return ConfigurationManager.AppSettings[value.ToString()];
        }

        /// <summary>
        /// Registra el mensage en el archivo log
        /// </summary>
        /// <param name="message"></param>
        void log(string message)
        {
            _valorUltimoError = message;
            _ultimoLog = DateTime.Now;

            string LOG_PATH = GetConfigValue(ConfiguracionKey.PATH_LOG);
            message = string.Format("[Fecha Hora:{0}]\n Message:{1}\n", DateTime.Now.ToString(), message);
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

        /// <summary>
        ///Método que procesa automáticamante los destinatarios para un envío "Activo" (el módulo está en curso o por cursarse).
        ///Los destinatarios marcados como "enviados" no se tienen en cuenta para las validaciones de password, ADNickName ni
        ///tampoco para verificar el Mail, salvo para eliminarse de un envío, que en este caso es porque lo borran del CRM
        ///entonces el sistema automáticamante lo borra del envío, aunque se encuentre enviado.
        /// </summary>
        private void ProcesarDestinatarios()
        {
            bool enviarMailBackoffice = false;
            if (!_ultimaNotificacionBackoffice.HasValue || _ultimaNotificacionBackoffice.Value.AddMinutes(Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["INTERVALO_MAIL_BACKOFFICE"])) <= DateTime.Now)
                enviarMailBackoffice = true;

            var em = new EnvioManager();
            var envios = em.GetActivos();
            foreach (var envioActivo in envios)
            {
                try
                {
                    List<Destinatario> destinatariosCRMerror = new List<Destinatario>();
                    //Obtengo Envio con Destinatarios verificados. No trae Gestiones de cambio ni nada referido a la planificación académica
                    //Solo carga los Destinatarios de Base de Datos y los que vienen del CRM.
                    Envio envio = em.ValidarDestinatarios(envioActivo.IdEnvio, destinatariosCRMerror);
                    // foreach (Destinatario destinatario in destinatariosCRMerror)
                    // envio.Destinatarios.Remove(destinatario);

                    //Envia un mail a Backoffice con el informe de los participantes que no tienen el Documento o el e-mail
                    //cargado en el CRM.
                    if (destinatariosCRMerror.Count > 0 && enviarMailBackoffice)
                        EnviarMailBackoffice(envio, destinatariosCRMerror);


                    // Graba en base de datos los Destinatarios procesados, también elimina los destinatarios marcados como eliminados. A su vez
                    // Graba o Elimina las credenciales y genera las Notificaciones Operativas que se enviarán a Help-Desk.
                    em.ActualizarDestinatariosEnvio(envio);
                }
                catch (Exception e)
                {
                    var mensaje = "Error al procesar el envio: " + envioActivo.IdEnvio + " - Error: " + e.Message;
                    log(mensaje + " -- StackTrace: >> " + e.StackTrace + "  -- Target: >> " + e.TargetSite);
                }
            }
            if (enviarMailBackoffice)
                _ultimaNotificacionBackoffice = DateTime.Now;
        }

        /// <summary>
        /// DRM
        /// </summary>
        private void ProcesarDestinatariosDRM()
        {
            var em = new EnvioDRMManager();
            var envios = em.GetListNoEnviadoNoCaducado().Where(e => e.IdEstado == (int)EnvioDRMManager.EstadoDRMEnvio.Enviado).ToList();
            foreach (var envioActivo in envios)
            {
                try
                {
                    em.ActualizarDestinatariosEnvio(envioActivo);
                }
                catch (Exception e)
                {
                    var mensaje = "Error al procesar el envio DRM: " + envioActivo.IdEnvio + " - Error: " + e.Message;
                    log(mensaje + " -- StackTrace: >> " + e.StackTrace + "  -- Target: >> " + e.TargetSite);
                }
            }
        }

        private void EnviarMailBackoffice(Envio envio, List<Destinatario> destinatariosCRM)
        {
            NotificacionOperativaManager _notificacionOperativaManager = new NotificacionOperativaManager();
            string bodyMail = string.Empty;
            string _asunto = string.Empty;

            StringBuilder SbFaltaDocumento = new StringBuilder();
            StringBuilder SbFaltaEmail = new StringBuilder();


            //MailTo al cual se le enviarán las Notificaciones Operativas, en este caso será Help-Desk.
            string mailTo = _notificacionOperativaManager.DESTINATARIO_MAIL_BACKOFFICE;
            if (_notificacionOperativaManager.DebeNotificar(null))
            {
                foreach (var destinatario in destinatariosCRM)
                {
                    try
                    {
                        if (_asunto.Equals(string.Empty))
                        {
                            _asunto = _notificacionOperativaManager.GetHead("head");
                            bodyMail = _notificacionOperativaManager.GetBody("bodyFaltanDatosCRM");

                            _asunto = _asunto.Replace("|Programa|", envio.Programa);
                            _asunto = _asunto.Replace("|Modulo|", envio.Modulo.Trim());
                            _asunto = _asunto.Replace("|Materia|", (!string.IsNullOrEmpty(envio.Materia)) ? "-" + envio.Materia.Trim() : "");
                            _asunto = _asunto.Replace("|IdEnvio|", " IdEnvio: " + envio.IdEnvio.ToString());

                            bodyMail = bodyMail.Replace("|Programa|", envio.Programa);
                            bodyMail = bodyMail.Replace("|Modulo|", envio.Modulo.Trim());
                            bodyMail = bodyMail.Replace("|UrlEnvioLumini|", _notificacionOperativaManager.URL_Lumini_Consulta_Envio + "?id=" + envio.IdEnvio);
                        }

                        string rowInfoUsuario = string.Empty;
                        rowInfoUsuario = _notificacionOperativaManager.GetTableRow();
                        rowInfoUsuario = rowInfoUsuario.Replace("|Apellido|", destinatario.Apellido);
                        rowInfoUsuario = rowInfoUsuario.Replace("|Nombre|", destinatario.Nombre);
                        rowInfoUsuario = rowInfoUsuario.Replace("|SegundoNombre|", destinatario.SegundoNombre);
                        rowInfoUsuario = rowInfoUsuario.Replace("|TipoDocumento|", destinatario.TipoDocumento);
                        rowInfoUsuario = rowInfoUsuario.Replace("|NumeroDocumento|", destinatario.Documento);
                        rowInfoUsuario = rowInfoUsuario.Replace("|Mail|", destinatario.EMail);
                        rowInfoUsuario = rowInfoUsuario.Replace("|ADNickName|", destinatario.ADNickName);

                        if (string.IsNullOrEmpty(destinatario.EMail))
                        {
                            if (SbFaltaEmail.Length.Equals(0))
                            {
                                SbFaltaEmail.Append("<br /><br />Los siguientes usuarios no tienen un E-mail cargado en el CRM:<br /><br /><table class='MsoNormalTable' border='1' cellspacing='0' cellpadding='0' width='47%' style='width:47.22%;border-collapse:collapse;border:none'>");
                                SbFaltaEmail.Append(_notificacionOperativaManager.GetTableHeader());
                            }
                            SbFaltaEmail.Append(rowInfoUsuario);
                        }

                        if (string.IsNullOrEmpty(destinatario.Nombre) || string.IsNullOrEmpty(destinatario.Apellido) || string.IsNullOrEmpty(destinatario.Documento) || string.IsNullOrEmpty(destinatario.TipoDocumento))
                        {
                            if (SbFaltaDocumento.Length.Equals(0))
                            {
                                SbFaltaDocumento.Append("<br /><br />Los siguientes usuarios no tienen un Nombre/Apellido/Tipo de Documento/Número de Documento cargado en el CRM:<br /><br /><table class='MsoNormalTable' border='1' cellspacing='0' cellpadding='0' width='47%' style='width:47.22%;border-collapse:collapse;border:none'>");
                                SbFaltaDocumento.Append(_notificacionOperativaManager.GetTableHeader());
                            }
                            SbFaltaDocumento.Append(rowInfoUsuario);
                        }
                    }
                    catch (Exception ex)
                    {
                        log("Método: EnviarMailBackoffice - Error: Error al procesar el destinatario con id "
                          + destinatario.IdDestinatario + " con el mail " + destinatario.EMail + " del envio " + envio.IdEnvio + " Excepción: " + ex.Message);
                    }
                }

                if (_asunto != string.Empty)
                {
                    //Builder que contendrá el HTML de los usuarios que no tienen cargado el número de documento en el CRM
                    if (SbFaltaDocumento.Length > 0)
                    {
                        SbFaltaDocumento.Append("</table>");
                        bodyMail += SbFaltaDocumento.ToString();
                    }

                    //Builder que contendrá el HTML de los usuarios que no tienen el E-mail cargado en CRM
                    if (SbFaltaEmail.Length > 0)
                    {
                        SbFaltaEmail.Append("</table>");
                        bodyMail += SbFaltaEmail.ToString();
                    }

                    bodyMail += _notificacionOperativaManager.GetFooter();
                    this.sendMail(mailTo, bodyMail, _asunto);
                }
            }
        }

        private void EnviarNotificacionesHelpDesk()
        {
            var noManager = new NotificacionOperativaManager();

            string bodyMail = string.Empty;
            string _asunto = string.Empty;

            //MailTo al cual se le enviarán las Notificaciones Operativas, en este caso será Help-Desk.
            string mailTo = noManager.DestinatarioNotificacion;

            List<NotificacionOperativaWrapper> lstNotifOperativas = new List<NotificacionOperativaWrapper>();

            //Se obtienen las Notificaciones Operativas que tienen fechaUltimaNotificacion = NULL
            foreach (DataRow row in noManager.GetPendientes().Rows)
            {
                try
                {
                    DateTime? fechaUltimaNotificacion = null;
                    if (row["FechaUltimaNotificacion"] != DBNull.Value)
                        fechaUltimaNotificacion = System.Convert.ToDateTime(row["FechaUltimaNotificacion"].ToString());

                    if (!noManager.DebeNotificar(fechaUltimaNotificacion))
                        continue;


                    int idNotificacion = System.Convert.ToInt32(row["Id"].ToString());
                    int idEnvioActual = System.Convert.ToInt32(row["IdEnvio"].ToString());
                    string programa = row["Programa"].ToString();
                    string modulo = row["Modulo"].ToString();
                    string materia = row["Materia"].ToString();
                    string adNickName = row["ADNickName"].ToString();
                    string apellido = row["Apellido"].ToString();
                    string segundoNombre = row["SegundoNombre"].ToString();
                    string nombre = row["Nombre"].ToString();
                    string tipoDocumento = row["TipoDocumento"].ToString();
                    string numeroDocumento = row["Documento"].ToString();
                    string emailDestinatario = row["E-mail"].ToString();

                    bool existeAD = System.Convert.ToBoolean(row["ExisteAD"].ToString());
                    bool passwordValida = System.Convert.ToBoolean(row["PasswordValida"].ToString());
                    bool mailValido = System.Convert.ToBoolean(row["MailValido"].ToString());
                    bool destinatariosValidos = System.Convert.ToBoolean(row["DestinatariosValidos"].ToString());


                    //Si es una Notificacion que indica que se cumplió la FEM y no se encontró al menos un Destinatario Validado, entonces
                    //se obtiene el Asunto y el Body de esa notificación en particular, de lo contrario se utiliza la plantilla predeterminada
                    //que recibirá Help-Desk
                    if (!destinatariosValidos)
                    {
                        _asunto = noManager.GetHead("headerDestinatariosInvalidos");
                        bodyMail = noManager.GetBody("bodyDestinatariosInvalidos");
                        mailTo += "|" + noManager.DESTINATARIO_MAIL_BACKOFFICE;
                    }
                    else
                    {
                        _asunto = noManager.GetHead("head");
                        bodyMail = noManager.GetBody("body");
                    }

                    _asunto = _asunto.Replace("|Programa|", programa);
                    _asunto = _asunto.Replace("|Modulo|", modulo.Trim());
                    _asunto = _asunto.Replace("|Materia|", (!string.IsNullOrEmpty(materia)) ? "-" + materia.Trim() : "");
                    _asunto = _asunto.Replace("|IdEnvio|", " IdEnvio: " + idEnvioActual.ToString());

                    bodyMail = bodyMail.Replace("|Programa|", programa);
                    bodyMail = bodyMail.Replace("|Modulo|", modulo);
                    bodyMail = bodyMail.Replace("|UrlEnvioLumini|", noManager.URL_Lumini_Consulta_Envio + "?id=" + idEnvioActual);

                    //Se agrupan las notificaciones de mail por IdEnvio, de forma tal que los mails no lleguen por cada destinatario
                    //que esté mal sinó que lleguen agrupados por Envío al que pertecenen y en un solo mail.
                    if (lstNotifOperativas.Any(n => n.IdEnvio == idEnvioActual))
                    {
                        //En el caso de ya existir al menos una Notificación Pendiente para el Envío, entonces se agrega a esa 
                        //notificación ya creada los datos del usuario que tiene conflicto, sumándolo a los usuarios que ya tenga
                        //agregada esa notificación.
                        NotificacionOperativaWrapper notif = lstNotifOperativas.Where(n => n.IdEnvio == idEnvioActual).ElementAt(0);

                        //Se agregan los IDs de las notificaciones que se procesan para luego recorrerlos y hacer el UPDATE y marcar
                        //esas notificaciones como Enviadas en la Base de Datos seteando el campo FechaUltimaNotificacion con el valor DateTime.Now
                        notif.ListaIDs.Add(idNotificacion);
                        notif.MailTo = mailTo;
                        notif.AsuntoMail = _asunto;


                        //Builder Principal que va a ser el HTML completo del Body del Mail, al cual se le harán Append() de otros Builders con HTML
                        if (notif.SbMain == null)
                        {
                            notif.SbMain = new StringBuilder();
                            notif.SbMain.Append(bodyMail);
                        }
                        this.GenerarFilaPorUsuario(existeAD, passwordValida, mailValido, notif, noManager, adNickName, apellido, segundoNombre, nombre, tipoDocumento, numeroDocumento, emailDestinatario);
                    }
                    else
                    {
                        //Si no existe ningun Notificacion Pendiente para este IdEnvio, entonces se crea la primera y se la agrega a 
                        //la lista llamada (lstNotifOperativas)
                        NotificacionOperativaWrapper notif = new NotificacionOperativaWrapper();
                        notif.IdEnvio = idEnvioActual;

                        //Se agregan los IDs de las notificaciones que se procesan para luego recorrerlos y hacer el UPDATE y marcar
                        //esas notificaciones como Enviadas en la Base de Datos seteando el campo FechaUltimaNotificacion con el valor DateTime.Now
                        notif.ListaIDs = new List<int>();
                        notif.ListaIDs.Add(idNotificacion);


                        notif.MailTo = mailTo;
                        notif.AsuntoMail = _asunto;

                        if (notif.SbMain == null)
                        {
                            notif.SbMain = new StringBuilder();
                            notif.SbMain.Append(bodyMail);
                        }
                        this.GenerarFilaPorUsuario(existeAD, passwordValida, mailValido, notif, noManager, adNickName, apellido, segundoNombre, nombre, tipoDocumento, numeroDocumento, emailDestinatario);
                        lstNotifOperativas.Add(notif);
                    }
                }
                catch (Exception exception)
                {
                    log("Método: EnviarNotificacionesOperativas - Error: Error al procesar NotificacionOperativa con el ID: "
                        + row["Id"] + " del envio " + row["IdEnvio"] + " Excepción: " + exception.Message);
                }
            }

            //Envio de notificaciones agrupadas por IdEnvío
            SendNotificacionOperativa(lstNotifOperativas, noManager);
        }

        private void SendNotificacionOperativa(List<NotificacionOperativaWrapper> lstNotifOperativas, NotificacionOperativaManager noManager)
        {
            foreach (NotificacionOperativaWrapper notif in lstNotifOperativas)
            {
                try
                {
                    //Builder que contendrá el HTML de los usuarios que no existen en el AD
                    if (notif.SbNoExisteAD != null)
                        notif.SbNoExisteAD.Append("</table>");

                    //Builder que contendrá el HTML de los usuarios que tienen la Password incorrecta en el AD
                    if (notif.SbPasswordInvalida != null)
                        notif.SbPasswordInvalida.Append("</table>");

                    //Builder que contendrá el HTML de los usuarios que tienen una estructura de E-Mail inválida.
                    if (notif.SbMailInvalido != null)
                        notif.SbMailInvalido.Append("</table>");

                    notif.SbMain.Append(notif.SbNoExisteAD);
                    notif.SbMain.Append(notif.SbPasswordInvalida);
                    notif.SbMain.Append(notif.SbMailInvalido);
                    notif.SbMain.Append(noManager.GetFooter());
                    notif.BodyMail = notif.SbMain.ToString();

                    this.sendMail(notif.MailTo, notif.BodyMail, notif.AsuntoMail);
                }
                catch (Exception exception)
                {
                    log("Método: EnviarNotificacionesOperativas - sendMail Error: Error al enviar mail de NotificacionOperativa para el IdEnvio: "
                        + notif.IdEnvio + " Excepción: " + exception.Message);
                }

                //Cada objeto dentro de la lista notif, contiene una lista de IDs que son las distintas notificaciones pertenecientes
                //al mismo IdEnvío que formaron el mail que se envío a Help-Desk. Recorro cada uno de esos IDs de notificaciones
                //operativas y actualizo una por una en Base de datos marcandolas como Enviadas, para ello se setea la propiedad
                //FechaUltimaNotificacion con el valor DateTime.Now y también se deja grabada en cada una de esas notificaciones el 
                //body del mail que se envió a Help-Desk para futuras consultas o reportes.
                foreach (int idNotif in notif.ListaIDs)
                    noManager.ActualizarEnvioNotificacion(idNotif, notif.BodyMail);
            }
        }

        private string ReemplazarValores(NotificacionOperativaManager notifOperativManager, string adNickName, string apellido, string segundoNombre, string nombre, string tipoDocumento, string numeroDocumento, string emailDestinatario)
        {
            string rowInfoUsuario = notifOperativManager.GetTableRow();
            rowInfoUsuario = rowInfoUsuario.Replace("|Apellido|", apellido);
            rowInfoUsuario = rowInfoUsuario.Replace("|Nombre|", nombre);
            rowInfoUsuario = rowInfoUsuario.Replace("|SegundoNombre|", segundoNombre);
            rowInfoUsuario = rowInfoUsuario.Replace("|TipoDocumento|", tipoDocumento);
            rowInfoUsuario = rowInfoUsuario.Replace("|NumeroDocumento|", numeroDocumento);
            rowInfoUsuario = rowInfoUsuario.Replace("|Mail|", emailDestinatario);
            rowInfoUsuario = rowInfoUsuario.Replace("|ADNickName|", adNickName);

            return rowInfoUsuario;
        }

        private void GenerarFilaPorUsuario(bool existeAD, bool passwordValida, bool mailValido, NotificacionOperativaWrapper notif, NotificacionOperativaManager notifOperativManager, string adNickName, string apellido, string segundoNombre, string nombre, string tipoDocumento, string numeroDocumento, string emailDestinatario)
        {
            //Si el Destinatario no existe en el AD, entonces verifica si ya existe agregada otra notificación de este mismo problema para
            //el mismo envío y de otro Destinatario. En este caso anexa esta nueva notificación a la ya existente y en el caso de 
            //no existir ninguna notificación agregada que se refiera a usuarios que no Existen en el Ad, genera un nuevo HTML con esta
            //notificación.
            if (!existeAD)
            {

                //Notif     >> Son las notificaciones que hay sobre un mismo envío.
                if (notif.SbNoExisteAD == null)
                {
                    notif.SbNoExisteAD = new StringBuilder();
                    notif.SbNoExisteAD.Append("<br />Los siguientes usuarios no se encuentran en el AD:<br /><br /><table class='MsoNormalTable' border='1' cellspacing='0' cellpadding='0' width='47%' style='width:47.22%;border-collapse:collapse;border:none'>");
                    notif.SbNoExisteAD.Append(notifOperativManager.GetTableHeader());
                }
                string rowFill = this.ReemplazarValores(notifOperativManager, adNickName, apellido, segundoNombre, nombre, tipoDocumento, numeroDocumento, emailDestinatario);
                notif.SbNoExisteAD.Append(rowFill);
            }


            //Si el Destinatario tiene la Password mal seteada en el AD, entonces verifica si ya existe agregada otra notificación de este mismo problema para
            //el mismo envío y de otro Destinatario. En este caso anexa esta nueva notificación a la ya existente y en el caso de 
            //no existir ninguna notificación agregada que se refiera a usuarios que tengan mal la Password, genera un nuevo HTML con esta
            //notificación.
            if (!passwordValida && existeAD)
            {
                if (notif.SbPasswordInvalida == null)
                {
                    notif.SbPasswordInvalida = new StringBuilder();
                    notif.SbPasswordInvalida.Append("<br /><br />Los siguientes usuarios no tienen la password correcta en el AD:<br /><br /><table class='MsoNormalTable' border='1' cellspacing='0' cellpadding='0' width='47%' style='width:47.22%;border-collapse:collapse;border:none'>");
                    notif.SbPasswordInvalida.Append(notifOperativManager.GetTableHeader());
                }
                string rowFill = this.ReemplazarValores(notifOperativManager, adNickName, apellido, segundoNombre, nombre, tipoDocumento, numeroDocumento, emailDestinatario);
                notif.SbPasswordInvalida.Append(rowFill);
            }

            //Si el Destinatario tiene un mail que tiene una estructura inválida, entonces verifica si ya existe agregada otra notificación de este mismo problema para
            //el mismo envío y de otro Destinatario. En este caso anexa esta nueva notificación a la ya existente y en el caso de 
            //no existir ninguna notificación agregada que se refiera a usuarios que tengan mal el mail, genera un nuevo HTML con esta
            //notificación.
            if (!mailValido)
            {
                if (notif.SbMailInvalido == null)
                {
                    notif.SbMailInvalido = new StringBuilder();
                    notif.SbMailInvalido.Append("<br /><br />Los siguientes usuarios tienen un E-mail Inválido:<br /><br /><table class='MsoNormalTable' border='1' cellspacing='0' cellpadding='0' width='47%' style='width:47.22%;border-collapse:collapse;border:none'>");
                    notif.SbMailInvalido.Append(notifOperativManager.GetTableHeader());
                }
                string rowFill = this.ReemplazarValores(notifOperativManager, adNickName, apellido, segundoNombre, nombre, tipoDocumento, numeroDocumento, emailDestinatario);
                notif.SbMailInvalido.Append(rowFill);
            }
        }

        private void MergeDatosEnvio()
        {
            var em = new EnvioManager();
            var envios = em.GetListEnviado();
            foreach (var envio in envios)
            {
                try
                {
                    envio.Bloques = new BloqueManager().GetList(envio.IdEnvio);
                    var bloquesSiplac = new SiplacManager().getBloquesByModuloAndMateria(envio.IdModulo, envio.IdMateria);
                    envio.MaterialExtracurricular = new MaterialExtracurricularManager().Get(envio.IdEnvio);
                    envio.estado = new Lumini.BusinessLogic.Envios.EstadoManager().Get(envio.IdEstado);
                    envio.GestionesDeCambio = new GestionDeCambioManager().GetList(envio.IdEnvio);

                    var regeneraCarpeta = false;

                    //Chequea actividades no existentes en la lista de siplac (eliminadas)
                    foreach (var bloqueEnvio in envio.Bloques)
                    {
                        if (bloquesSiplac.Exists(bl => bl.IdSiplac.Equals(bloqueEnvio.IdSiplac)))
                        {
                            foreach (var actividadEnvio in bloqueEnvio.Actividades)
                            {
                                if (!bloquesSiplac.Single(bl => bl.IdSiplac.Equals(bloqueEnvio.IdSiplac)).Actividades.Exists(ac => ac.IdSiplac.Equals(actividadEnvio.IdSiplac)))
                                {
                                    var bloque = bloquesSiplac.Single(bl => bl.IdSiplac.Equals(bloqueEnvio.IdSiplac));
                                    actividadEnvio.EnEliminacion = true;
                                    var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Bloque, bloque.IdSiplac);
                                    envio.GestionesDeCambio.Add(gc);
                                }
                            }
                        }

                    }

                    foreach (var b in bloquesSiplac)
                    {
                        if (envio.Bloques.Exists(bl => bl.IdSiplac.Equals(b.IdSiplac)))
                        {
                            var bloque = envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac));
                            if (b.Fecha != bloque.Fecha || b.Aula != bloque.Aula || bloque.Horario != b.Actividades.First().Horario.Substring(0, 6) + b.Actividades.Last().Horario.Substring(6))
                            {
                                //RR:Agregar metodo que guarde cambios de horario y aula (nivel atómico)
                                var modificacionBloque = new ModificacionBloque() { IdSiplac = bloque.IdSiplac };
                                _reflectionManager.setId(modificacionBloque, "IdBloque", bloque.IdBloque);
                                _reflectionManager.setId(modificacionBloque, "IdEnvio", bloque.IdEnvio);

                                if (b.Aula != bloque.Aula)
                                {
                                    modificacionBloque.TipoCambio = ModificacionBloque.TipoCambioEnum.Aula;
                                }
                                else
                                {
                                    modificacionBloque.TipoCambio = ModificacionBloque.TipoCambioEnum.Horario;
                                }
                                bloque.ModificacionesBloque.Add(modificacionBloque);
                                var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Bloque, b.IdSiplac);
                                envio.GestionesDeCambio.Add(gc);
                            }

                            if (em.ActualizarPropiedadesBloque(bloque, b))
                                regeneraCarpeta = true;

                            foreach (var a in b.Actividades)
                            {

                                if (!bloque.Actividades.Exists(ac => ac.IdSiplac.Equals(a.IdSiplac)))
                                {
                                    new ReflectionManager().setIdInAllElements(a, "IdBloque", bloque.IdBloque);
                                    new ReflectionManager().setIdInAllElements(a, "IdEnvio", bloque.IdEnvio);

                                    //De esta forma no inserta los materiales que pudiera llegar a tener la actividad agregada.
                                    a.Materiales.Clear();

                                    bloque.Actividades.Add(a);
                                }
                                else
                                {
                                    var actividadEnvio = bloque.Actividades.Single(ac => ac.IdSiplac.Equals(a.IdSiplac));
                                    foreach (var m in a.Materiales)
                                    {
                                        var materialEnvio = actividadEnvio.Materiales.SingleOrDefault(ma => ma.IdSiplac.Equals(m.IdSiplac));
                                        if (materialEnvio != null)
                                        {
                                            if (materialEnvio.Comentario != m.Comentario)
                                            {
                                                materialEnvio.Comentario = m.Comentario;
                                            }
                                        }
                                    }
                                    ActualizarPropiedadesActividad(envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac)).Actividades.Single(ac => ac.IdSiplac.Equals(a.IdSiplac)), a);

                                    if (ActualizarProfesores(envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac)).Actividades.Single(ac => ac.IdSiplac.Equals(a.IdSiplac)), a))
                                    {
                                        var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Profesor, b.IdSiplac);
                                        envio.GestionesDeCambio.Add(gc);
                                    }

                                }
                            }
                        }
                    }

                    em.InsertOrUpdate(envio, regeneraCarpeta, false);
                }
                catch (Exception e)
                {
                    var mensaje = "Error al procesar el envio: " + envio.IdEnvio + " - Error: " + e.Message;
                    log(mensaje + " -- StackTrace: >> " + e.StackTrace + "  -- Target: >> " + e.TargetSite);
                }

            }


        }

        private bool ActualizarProfesores(Actividad actividad, Actividad actividadSiplac)
        {
            bool modificada = false;
            foreach (var p in actividad.Profesores)
            {
                if (!actividadSiplac.Profesores.Exists(pr => pr.IdSiplac.Equals(p.IdSiplac)))
                {
                    modificada = true;
                    p.EnEliminacion = true;
                }
            }


            foreach (var p in actividadSiplac.Profesores)
            {
                if (!actividad.Profesores.Exists(pr => pr.IdSiplac.Equals(p.IdSiplac)))
                {
                    modificada = true;
                    _reflectionManager.setIdInAllElements(p, "IdEnvio", actividad.IdEnvio);
                    _reflectionManager.setIdInAllElements(p, "IdBloque", actividad.IdBloque);
                    _reflectionManager.setIdInAllElements(p, "IdActividad", actividad.IdActividad);
                    actividad.Profesores.Add(p);

                }
            }

            return modificada;
        }

        private void ActualizarPropiedadesActividad(Actividad actividad, Actividad actividadSiplac)
        {

            if (actividad.Horario != actividadSiplac.Horario)
            {

                actividad.Horario = actividadSiplac.Horario;
            }
            if (actividad.Titulo != actividadSiplac.Titulo)
            {

                actividad.Titulo = actividadSiplac.Titulo;
            }


        }

        private void NotificarDestinatariosGCEnvio()
        {
            var nm = new NotificacionDestinatarioGCManager();
            foreach (DataRow row in nm.GetNotificacionesDestinatario().Rows)
            {
                try
                {
                    int _idNotificacion = int.Parse(row["Id"].ToString());
                    string programa = row["Programa"].ToString();
                    string _mailTo = row["EMail"].ToString();
                    string _asunto = ConfigurationSettings.AppSettings["ASUNTO_GDC_MAIL"].ToString();
                    string _body = row["BodyMail"].ToString();
                    int idEnvio = Convert.ToInt32(row["IdEnvio"]);
                    int idDestinatario = Convert.ToInt32(row["IdDestinatario"]);
                    bool o;
                    Boolean.TryParse(row["CampusVirtual"].ToString(), out o);
                    bool _campusVirtual = o;

                    if (_campusVirtual)
                        _asunto = ConfigurationSettings.AppSettings["ASUNTO_CAMPUSVIRTUAL_GDC_MAIL"].ToString();

                    sendMailDestinatario(string.Empty, _mailTo, _body, _asunto, true, true, false, _campusVirtual);
                    nm.ActualizarEnvioNotificacion(_idNotificacion);
                }
                catch (Exception ex)
                {
                    log("Método: NotificarDestinatariosGCEnvio - Error: Error al procesar el destinatario con id "
                      + row["IdDestinatario"] + " con el mail " + row["EMail"] + " del envio " + row["IdEnvio"] + " Excepción: " + ex.Message);
                }
            }
        }

        private void EnviarAvisoDeRechazo(Envio envio)
        {
            EnviosRechazadosManager erm = new EnviosRechazadosManager();

            string _urlLumini = ConfigurationManager.AppSettings["URL_LUMINI_CONSULTA_ENVIO"].ToString();
            string _mailTo = ConfigurationManager.AppSettings["DESTINATARIO_MAIL_ENVIO_RECHAZADO"].ToString();

            string _asunto = erm.GetHead("head");
            string bodyMail = erm.GetBody("body");

            _asunto = _asunto.Replace("|IDENVIO|", envio.IdEnvio.ToString());
            bodyMail = bodyMail.Replace("|IDENVIO|", envio.IdEnvio.ToString());
            bodyMail = bodyMail.Replace("|UrlEnvioLumini|", _urlLumini + "?id=" + envio.IdEnvio.ToString());
            bodyMail = bodyMail.Replace("|Programa|", envio.Programa);
            bodyMail = bodyMail.Replace("|Modulo|", envio.Modulo);

            bodyMail += erm.GetFooter();

            sendMailEnvioRechazado(_mailTo, bodyMail, _asunto);
        }

        private void ActualizarEstadoEnvios()
        {
            var em = new EnvioManager();
            var sm = new SiplacManager();
            var dm = new DestinatarioManager();
            var enCalidad = em.GetListEnCalidad();

            var envios = enCalidad.Where(envio => _pacManager.ProgramaActivo(envio.IdPrograma)).Select(e => em.GetDatosAprobados(e.IdEnvio));

            foreach (var envio in envios)
            {
                try
                {
                    using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                    {
                        bool regenera = em.RegenerarEnviosAprobados(envio);
                        if (envio.GestionDeCambioPendiente)
                        {
                            em.RechazadoPorGC(envio, "Proceso Automatico");
                            EnviarAvisoDeRechazo(envio);
                        }
                        else
                        {
                            em.InsertOrUpdate(envio, regenera, false);

                            if (envio.IdEstado == (int)EnvioManager.EstadoEnvio.AprobadoPorCalidad || envio.IdEstado == (int)EnvioManager.EstadoEnvio.RevisadoPorCalidad)
                            {
                                var modulosSiplac = sm.GetModulos(envio.IdPrograma);
                                var modulo = modulosSiplac.Find(m => m.Id == envio.IdModulo);

                                if (modulo.FechaFEM <= DateTime.Now)
                                {
                                    DestinatarioManager _destinatarioManager = new DestinatarioManager();
                                    envio.Destinatarios = _destinatarioManager.GetListPersistidos(envio);
                                    _destinatarioManager.ExisteInformacionCredenciales(envio.Destinatarios);
                                    _destinatarioManager.ValidarMails(envio.Destinatarios);

                                    List<Destinatario> destinatariosValidos = new List<Destinatario>();
                                    foreach (Destinatario destinatario in envio.Destinatarios)
                                    {
                                        if (!string.IsNullOrEmpty(destinatario.ADNickName) && destinatario.ADNickName.Trim().ToLower() == ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().Trim().ToLower())
                                            continue;

                                        if (!string.IsNullOrEmpty(destinatario.ADNickName) && destinatario.EmailVerificado && destinatario.InformacionCredenciales)
                                            destinatariosValidos.Add(destinatario);
                                    }


                                    if (destinatariosValidos.Count > 0)
                                        em.Enviado(envio, "Proceso Automatico");
                                    else
                                    {
                                        //Se envía un mail a la mesa de ayuda avisando que no hay destinatarios en
                                        // el envío o que los destinatarios que existen no están OK. Ademas hay que frenar el envío por
                                        // más que se haya cumplido la FEM.
                                        Destinatario destinatario = envio.Destinatarios.Where(d => d.ADNickName.Trim().ToLower() == ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().Trim().ToLower()).ElementAt(0);
                                        new NotificacionOperativaManager().Notificar(destinatario, envio, !string.IsNullOrEmpty(destinatario.ADNickName), destinatario.InformacionCredenciales, destinatario.EmailVerificado, false);

                                    }
                                }
                            }
                        }
                        scope.Complete();
                    }
                }
                catch (Exception ex)
                {
                    var mensaje = "Error al procesar el envio: " + envio.IdEnvio + " - Error: " + ex.Message;
                    log(mensaje + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
            }
        }

        /// <summary>
        /// Cambia estado a Enviado si esta aprobado por calidad
        /// </summary>
        private void ActualizarEstadoEnviosDRM()
        {
            var em = new EnvioDRMManager();
            var sm = new SiplacManager();
            var dm = new DestinatarioDRMManager();
            var enCalidad = em.GetListEnCalidad();

            var envios = enCalidad.Select(e => em.GetDatosAprobados(e.IdEnvio));

            foreach (var envio in envios)
            {
                try
                {
                    using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                    {
                        em.InsertOrUpdate(envio, false, false);

                        if (envio.IdEstado == (int)EnvioDRMManager.EstadoDRMEnvio.Aprobado)
                        {
                            if (DateTime.Compare(DateTime.Now, envio.FechaCaducidad) > 0)
                                continue;

                            DestinatarioDRMManager _destinatarioManager = new DestinatarioDRMManager();
                            envio.Destinatarios = _destinatarioManager.GetListPersistidos(envio);

                            if (envio.Destinatarios.Count > 0)
                                em.Enviado(envio, "Proceso Automatico");

                        }
                        scope.Complete();
                    }
                }
                catch (Exception ex)
                {
                    var mensaje = "Error al procesar el envio DRM: " + envio.IdEnvio + " - Error: " + ex.Message;
                    log(mensaje + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                }
            }
        }

        void sendMailDestinatario(string url, string mailto, string body, string subject, bool sendCCO, bool IsGDC, bool isNotif)
        {
            sendMailDestinatario(url, mailto, body, subject, sendCCO, IsGDC, isNotif, false);
        }

        void sendMailDestinatario(string url, string mailto, string body, string subject, bool sendCCO, bool IsGDC, bool isNotif, bool isCampusVirtual)
        {
            MailMessage _mail = new MailMessage();
            _mail.To.Add((new MailAddress(mailto)));

            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

            //Add Image

            if (!isNotif)
            {
                LinkedResource theEmailImage = new LinkedResource(ConfigurationManager.AppSettings["URL_IMAGEN_MAIL"]);
                theEmailImage.ContentId = "myImageID";
                htmlView.LinkedResources.Add(theEmailImage);
            }

            if (IsGDC)
            {
                LinkedResource warningImage = new LinkedResource(ConfigurationManager.AppSettings["URL_IMAGEN_ADVERTENCIA"]);
                warningImage.ContentId = "alertImage";
                htmlView.LinkedResources.Add(warningImage);
            }

            //Add view to the Email Message
            _mail.AlternateViews.Add(htmlView);

            string mailFrom = String.Empty;
            string mailNameFrom = String.Empty;
            if (isCampusVirtual)
            {
                mailFrom = GetConfigValue(ConfiguracionKey.MAIL_FROM_CAMPUSVIRTUAL);
                mailNameFrom = GetConfigValue(ConfiguracionKey.MAIL_FROM_CAMPUSVIRTUAL_DISPLAY_NAME);
            }
            else
            {
                mailFrom = GetConfigValue(ConfiguracionKey.MAIL_FROM_MATERIALDIGITAL);
                mailNameFrom = GetConfigValue(ConfiguracionKey.MAIL_FROM_MDIGITAL_DISPLAY_NAME);
            }

            _mail.From = new MailAddress(mailFrom, mailNameFrom);
            _mail.Subject = subject;
            _mail.IsBodyHtml = true;
            _mail.Body = body;
            _mail.ReplyToList.Add(GetConfigValue(ConfiguracionKey.MAIL_REPLY_TO));


            SmtpClient _send = new SmtpClient();

            _send.Send(_mail);
        }

        void sendMailDestinatarioDRM(string url, string mailto, string body, string subject, bool sendCCO, bool isNotif, string _logo)
        {
            MailMessage _mail = new MailMessage();
            _mail.To.Add((new MailAddress(mailto)));

            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

            //Add Image

            if (isNotif)
            {
                LinkedResource theEmailImage = new LinkedResource(_logo);
                theEmailImage.ContentId = "myImageID";
                htmlView.LinkedResources.Add(theEmailImage);
            }

            //Add view to the Email Message
            _mail.AlternateViews.Add(htmlView);

            string mailFrom = String.Empty;
            string mailNameFrom = String.Empty;

            mailFrom = GetConfigValue(ConfiguracionKey.MAIL_FROM_ENVIO_DRM);
            mailNameFrom = GetConfigValue(ConfiguracionKey.MAIL_FROM_ENVIO_DRM_DISPLAY_NAME);

            _mail.From = new MailAddress(mailFrom, mailNameFrom);
            _mail.Subject = subject;
            _mail.IsBodyHtml = true;
            _mail.Body = body;
            _mail.ReplyToList.Add(GetConfigValue(ConfiguracionKey.MAIL_REPLY_TO));

            SmtpClient _send = new SmtpClient();

            _send.Send(_mail);
        }

        /// <summary>
        /// Envia la notificación a los aprobadores de AD para el envio de material digital
        /// </summary>
        void NotificarAprobacionesEnvio()
        {
            var nm = new NotificacionAprobadorManager();
            foreach (DataRow row in nm.GetNotificacionesAprobador().Rows)
            {
                try
                {
                    int _idNotificacion = int.Parse(row["Id"].ToString());
                    string _mailTo = row["EMail"].ToString();
                    string _asunto = "Aprobación Solicitada";
                    string _body = "Se ha solicitado aprobación del envío: " + row["IdEnvio"].ToString() + "</br><a href='" + ConfigurationManager.AppSettings["URL_LUMINI_APROBACION"] + "'>Sitio de Aprobación</a>";
                    sendMail(string.Empty, _mailTo, _body, _asunto, true);
                    nm.ActualizarEnvioNotificacion(_idNotificacion);
                }
                catch (Exception ex)
                {
                    log("Método: NotificarAprobacionesEnvio - Error: Error al procesar la notificación con id "
                        + row["Id"] + " del envio " + row["IdEnvio"] + " Excepción: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Envia la notificación a los aprobadores de AD para el envio de DRM
        /// </summary>
        void NotificarAprobacionesEnvioDRM()
        {
            var nm = new NotificacionAprobadorDRMManager();
            foreach (DataRow row in nm.GetNotificacionesAprobador().Rows)
            {
                try
                {
                    int _idNotificacion = int.Parse(row["Id"].ToString());
                    string _mailTo = row["EMail"].ToString();
                    string _asunto = "Aprobación Solicitada";
                    string _body = "Se ha solicitado aprobación del envío DRM: " + row["IdEnvio"].ToString() + "</br><a href='" + ConfigurationManager.AppSettings["URL_LUMINI_APROBACION_DRM"] + "'>Sitio de Aprobación</a>";
                    sendMail(string.Empty, _mailTo, _body, _asunto, true);
                    nm.ActualizarEnvioNotificacion(_idNotificacion);
                }
                catch (Exception ex)
                {
                    log("Método: NotificarAprobacionesEnvioDRM - Error: Error al procesar la notificación con id "
                        + row["Id"] + " del envio DRM " + row["IdEnvio"] + " Excepción: " + ex.Message);
                }
            }
        }



        //Genera y manda la notificacion al destinatario
        void _GenerarNotificacionDestinatario(NotificacionDestinatarioManager nm, DataRow row)
        {
            var _usuarioManager = new UsuarioManager();
            var mm = new MailManager();
            int _idNotificacion = int.Parse(row["Id"].ToString());
            string programa = row["Programa"].ToString();
            string link = ConfigurationManager.AppSettings["URL_FRONT_END"];
            string link_campus = ConfigurationManager.AppSettings["URL_CAMPUS_FRONT_END"];
            string _mailTo = row["EMail"].ToString();
            string nombre = row["Nombre"].ToString();
            string modulo = row["Modulo"].ToString();
            string ADNickName = row["ADNickName"].ToString().ToLower();
            string TipoDocumento = row["TipoDocumento"].ToString();
            string Documento = row["Documento"].ToString();
            int IdEnvio = Convert.ToInt32(row["IdEnvio"].ToString());
            int IdDestinatario = Convert.ToInt32(row["IdDestinatario"].ToString());
            bool CampusVirtual = Convert.ToBoolean(row["CampusVirtual"].ToString());
            bool UnicoModulo = Convert.ToBoolean(row["UnicoModulo"].ToString());
            string UrlAulaVirtual = (row["UrlAulaVirtual"] != null) ? row["UrlAulaVirtual"].ToString() : null;
            string PasswordAulaVirtual = (row["PasswordAulaVirtual"] != null) ? row["PasswordAulaVirtual"].ToString() : null;
            string _asunto = String.Empty;
            string _body = String.Empty;
            var fechaInicio = string.Empty;
            var horaInicio = string.Empty;
            var moduloNumeroIngles = string.Empty;

            var menorBloque = new Bloque();
            var bloquesDTO = new BloqueManager().GetList(IdEnvio);
            var menorFecha = DateTime.MaxValue;

            /*********Se agregan estas dos lineas para contemplar el mensaje de zoom para focalizados**********/
            Envio envio = new EnvioManager().GetFromID(IdEnvio);
            var zoom_focalizado = Convert.ToBoolean(ConfigurationManager.AppSettings["ZOOM_FOCALIZADO"]);
            /**************************************************************************************************/

            foreach (var bloque in bloquesDTO)
            {
                if (bloque.Fecha < menorFecha)
                {
                    menorFecha = bloque.Fecha;
                    fechaInicio = bloque.Fecha.ToShortDateString();
                    horaInicio = bloque.Horario;
                }
            }



            if (string.Equals(ADNickName, ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower(), StringComparison.CurrentCultureIgnoreCase)) return;

            var usuario = _usuarioManager.Get(ADNickName);
            if (usuario != null)
            {
                if (usuario.CredencialesEnviadas)
                {
                    if (CampusVirtual)
                    {
                        _asunto = mm.GetHeadCV(false);
                        _body = mm.GetBodyCV(false).Replace("#", link_campus);

                        /*********Se agregan para contemplar el mensaje de Link de Zoom para focalizados y demas programas **********/
                        if (!string.IsNullOrEmpty(UrlAulaVirtual))
                        {
                            _body = _body.Replace("|primerafraseES|", "Debajo encontrarás los links para acceder a los materiales de estudio y a las clases en vivo de tu programa <b>|Programa|</b>.");
                            _body = _body.Replace("|primerafraseEN|", "Below you will find the links to access study materials and live classes for your program <b>|Programa|</b>.");

                            string _zoom = "Para acceder a la Clase en Vivo ingresá al siguiente link:<br/><a href='" + UrlAulaVirtual + "'>" + UrlAulaVirtual + "</a>";
                            if (!String.IsNullOrEmpty(PasswordAulaVirtual))
                                _zoom += "<br/>Password: " + PasswordAulaVirtual + "";

                            _zoom += "<br/><br/><b>Recordá que en el campus virtual encontrarás la agenda y los materiales de cada clase y a través de Zoom accedes a las clases en vivo.</b>";
                            _body = _body.Replace("|ZoomES|", _zoom);

                            string _zoomen = "To Access live classes via Zoom, please click on the following link:<br/><a href='" + UrlAulaVirtual + "'>" + UrlAulaVirtual + "</a>";
                            if (!String.IsNullOrEmpty(PasswordAulaVirtual))
                                _zoomen += "<br/>Password: " + PasswordAulaVirtual + "";
                            _body = _body.Replace("|ZoomEN|", _zoomen);

                        }
                        else
                        {
                            _body = _body.Replace("|primerafraseES|", "Se encuentran disponibles en el campus virtual, nuevas materias y materiales académicos, de tu programa <b>|Programa|</b>.");
                            _body = _body.Replace("|primerafraseEN|", "New subjects and academic materials for your program <b>|Programa|</b> are now available at IAE's Online Campus.");
                            _body = _body.Replace("|ZoomES|", "");
                            _body = _body.Replace("|ZoomEN|", "");
                        }
                        /**********************************************************************************/

                    }
                    else
                    {
                        _asunto = mm.GetHead(false);
                        _body = mm.GetBody(false).Replace("#", link);
                        if (UnicoModulo)
                        {
                            _body = _body.Replace("<b>|Modulo|</b> de tu ", "");
                            _body = _body.Replace("<b>module number |ModuloIngles|</b>", "");
                        }
                    }
                }
                else
                {
                    if (CampusVirtual)
                    {
                        _asunto = mm.GetHeadCV(true);
                        _body = mm.GetBodyCV(true).Replace("#", link_campus);
                        _body = _body.Replace("|Password|", Encryptation.Decrypt(usuario.Password));
                        _body = _body.Replace("|NumeroModulo|", modulo);

                        /*********Se agregan para contemplar el mensaje de Link de Zoom para focalizados y demas programas **********/
                        if (!string.IsNullOrEmpty(UrlAulaVirtual))
                        {
                            _body = _body.Replace("|primerafraseES|", "Debajo encontrarás los links para acceder a los materiales de estudio y a las clases en vivo de tu programa <b>|Programa|</b>.");
                            _body = _body.Replace("|primerafraseEN|", "Below you will find the links to access study materials and live classes for your program <b>|Programa|</b>.");

                            string _zoom = "Para acceder a la Clase en Vivo ingresá al siguiente link:<br/><a href='" + UrlAulaVirtual + "'>" + UrlAulaVirtual + "</a>";
                            if (!String.IsNullOrEmpty(PasswordAulaVirtual))
                                _zoom += "<br/>Password: " + PasswordAulaVirtual + "";

                            _zoom += "<br/><br/><b>Recordá que en el campus virtual encontrarás la agenda y los materiales de cada clase y a través de Zoom accedes a las clases en vivo.</b>";
                            _body = _body.Replace("|ZoomES|", _zoom);

                            string _zoomen = "To Access live classes via Zoom, please click on the following link:<br/><a href='" + UrlAulaVirtual + "'>" + UrlAulaVirtual + "</a>";
                            if (!String.IsNullOrEmpty(PasswordAulaVirtual))
                                _zoomen += "<br/>Password: " + PasswordAulaVirtual + "";
                            _body = _body.Replace("|ZoomEN|", _zoomen);
                        }
                        else
                        {
                            _body = _body.Replace("|primerafraseES|", "Bienvenido al IAE Business School. Nos es muy grato saber que vas a formar parte del programa |Programa|, y para ello deberás acceder a tu material de estudio.");
                            _body = _body.Replace("|primerafraseEN|", "Welcome to IAE Business School! We are very happy to know that you will be joining IAE's |Programa| program. To that end, you will need to access your academic materials.");
                            _body = _body.Replace("|ZoomES|", "");
                            _body = _body.Replace("|ZoomEN|", "");
                        }
                        /**********************************************************************************/
                    }
                    else
                    {
                        _asunto = mm.GetHead(true);
                        _body = mm.GetBody(true).Replace("#", link);
                        _body = _body.Replace("|Password|", Encryptation.Decrypt(usuario.Password));
                        if (UnicoModulo)
                        {
                            _body = _body.Replace("<li><b>Número de módulo =</b> |NumeroModulo|</li>", "");
                            _body = _body.Replace("<li><b>Module Number =</b> |NumeroModulo|</li>", "");

                            _body = _body.Replace("<b>Fecha y hora de inicio del módulo = </b>", "<b>Fecha y hora de inicio = </b>");
                            _body = _body.Replace("<b>Date and Time when Module starts = </b>", "<b>Date and Time when Program starts = </b>");
                        }

                        _body = _body.Replace("|NumeroModulo|", modulo);
                    }
                }


                horaInicio = getPrimerHora(horaInicio);
                moduloNumeroIngles = modulo;
                moduloNumeroIngles = (moduloNumeroIngles.Contains("Modulo ")) ? moduloNumeroIngles.Replace("Modulo ", "").Trim() : modulo;

                _asunto = _asunto.Replace("|Programa|", programa);
                _asunto = (UnicoModulo ? _asunto.Replace("|Modulo|", "") : _asunto.Replace("|Modulo|", modulo));
                _asunto = _asunto.Replace("|Materia|", string.Empty);

                _body = _body.Replace("|Usuario|", usuario.ADNickName);
                _body = _body.Replace("|Programa|", programa);
                _body = _body.Replace("|Nombre|", nombre);
                _body = _body.Replace("|Modulo|", modulo);
                _body = _body.Replace("|Materia|", string.Empty);
                _body = _body.Replace("|Fecha|", fechaInicio);
                _body = _body.Replace("|Hora|", horaInicio);
                _body = _body.Replace("|ModuloIngles|", moduloNumeroIngles);

                try
                {
                    sendMailDestinatario(string.Empty, _mailTo, _body, _asunto, true, false, true, CampusVirtual);
                    if (usuario != null && !usuario.CredencialesEnviadas)
                        _usuarioManager.CredencialesEnviadas(usuario.ADNickName);
                    nm.ActualizarDestinatarioEnviado(IdDestinatario, IdEnvio, true);
                    nm.Update(_idNotificacion, true, _mailTo, null, DateTime.Now);
                }
                catch (Exception ex)
                {
                    var log = new LogError
                    {
                        Fecha = DateTime.Now,
                        MensajeError = ex.Message,
                        StackTrace = ex.StackTrace,
                        TipoExcepcion = Convert.ToInt32(LogError.TipoError.DESTINATARIO),
                        Mail = _mailTo,
                        Documento = Documento,
                        TipoDocumento = TipoDocumento,
                        IdEnvio = IdEnvio,
                        Programa = programa,
                        Modulo = modulo,
                        ADNickName = ADNickName
                    };
                    _logManager.Insert(log);
                    nm.ActualizarDestinatarioEnviado(IdDestinatario, IdEnvio, false);
                }
            }
        }

        //
        //Notifica Destinatario para Material Academico
        //
        void NotificarDestinatariosEnvio()
        {
            var nm = new NotificacionDestinatarioManager();

            foreach (DataRow row in nm.GetNotificacionesDestinatario(ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower()).Rows)
            {
                try
                {
                    if (Convert.ToBoolean(row["CampusVirtual"].ToString()))
                        continue;

                    _GenerarNotificacionDestinatario(nm, row);
                }
                catch (Exception exception)
                {
                    log("Método: NotificarDestinatariosEnvio - Error: Error al procesar el destinatario "
                        + row["ADNickName"] + " del envio " + row["IdEnvio"] + " Excepción: " + exception.Message);
                }

            }
        }

        //
        //Notifica Destinatario para Campus Virtual
        //
        void NotificarDestinatariosEnvioCampusVirtual()
        {
            var nm = new NotificacionDestinatarioManager();
            foreach (DataRow row in nm.GetNotificacionesDestinatario(ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower()).Rows)
            {
                try
                {
                    if (!Convert.ToBoolean(row["CampusVirtual"].ToString()))
                        continue;

                    DateTime d;
                    DateTime.TryParse(row["FechaAlta"].ToString(), out d);

                    if (d.AddMinutes(Convert.ToInt32(ConfigurationManager.AppSettings["NOTIFICACION_CAMPUSVIRTUAL_INTERVALO"])) > DateTime.Now)
                        continue;
                    
                    var usuarios = _campusWebService.GetUsuariosParticipantes().Where(user => user.User.UserName.ToLower() == row["ADNickName"].ToString().ToLower()).FirstOrDefault();

                    if (usuarios != null && _campusWebService.GetUsuarioParticipanteEnrolado(Convert.ToInt32(row["IdPrograma"]), Convert.ToInt32(usuarios.User.Identifier)))
                        _GenerarNotificacionDestinatario(nm, row);
                    else
                        continue;
                }
                catch (Exception exception)
                {
                    log("Método: NotificarDestinatariosEnvio - Error: Error al procesar el destinatario "
                        + row["ADNickName"] + " del envio " + row["IdEnvio"] + " Excepción: " + exception.Message);
                }
            }
        }

        void NotificarDestinatariosEnvioDRM()
        {
            var nm = new NotificacionDestinatarioDRMManager();
            var _usuarioManager = new UsuarioDRMManager();
            var _usuarioIAEPublishingManager = new UsuarioIAEPublishingManager();

            foreach (DataRow row in nm.GetNotificacionesDestinatario().Rows)
            {
                try
                {
                    var mm = new MailManager();
                    int _idNotificacion = int.Parse(row["Id"].ToString());
                    string link = ConfigurationManager.AppSettings["URL_FRONT_END_DRM"];
                    string _mailTo = row["EMail"].ToString();
                    string nombre = row["Nombre"].ToString();
                    string EMail = row["EMail"].ToString();
                    int IdEnvio = Convert.ToInt32(row["IdEnvio"].ToString());
                    int IdUsuario = Convert.ToInt32(row["IdUsuario"].ToString());
                    int IdUsuarioPublishing = Convert.ToInt32(row["IdUsuarioPublishing"].ToString());
                    int IdDestinatario = Convert.ToInt32(row["IdDestinatario"].ToString());
                    string _asunto = String.Empty;
                    string _body = String.Empty;
                    var fechaInicio = string.Empty;
                    var horaInicio = string.Empty;
                    EnvioDRM envio = (new EnvioDRMManager()).Get(IdEnvio);
                    string _logo = String.Empty;

                    // if (string.Equals(EMail, ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().ToLower() + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToString().ToLower(), StringComparison.CurrentCultureIgnoreCase)) continue;

                    UsuarioDRM usuario = new UsuarioDRM(); ;
                    if (!envio.isPublishing)
                    {
                        usuario = _usuarioManager.GetById(IdUsuario);
                        if (usuario != null)
                        {

                            if (usuario.CredencialesEnviadas)
                            {

                                _asunto = mm.GetHeadDRM(false);
                                _body = mm.GetBodyDRM(false).Replace("#", link);
                                _body = _body.Replace("|Password|", Encryptation.Decrypt(usuario.Password));

                            }
                            else
                            {
                                _asunto = mm.GetHeadDRM(true);
                                _body = mm.GetBodyDRM(true).Replace("#", link);
                                _body = _body.Replace("|Password|", Encryptation.Decrypt(usuario.Password));

                            }
                            _body = _body.Replace("|Usuario|", usuario.Email);
                            _logo = ConfigurationManager.AppSettings["URL_IMAGEN_MAIL"];
                        }
                    }
                    else
                    {
                        var usuarioP = _usuarioIAEPublishingManager.Get(IdUsuarioPublishing);
                        if (usuarioP != null)
                        {

                            _asunto = mm.GetHeadDRMPublishing(false);
                            _body = mm.GetBodyDRMPublishing(false).Replace("#", link);
                            _body = _body.Replace("|Password|", usuarioP.UsuarioPassword);
                            _body = _body.Replace("|Usuario|", usuarioP.UsuarioLogin);
                            _body = _body.Replace("|UsuarioNombre|", usuarioP.UsuarioNombre);
                            _body = _body.Replace("|UsuarioApellido|", usuarioP.UsuarioApellido);
                            _logo = ConfigurationManager.AppSettings["URL_IMAGEN_MAIL_PUBLISHING"];
                        }

                    }

                    _asunto = _asunto.Replace("|Descripcion|", envio.Descripcion);
                    _body = _body.Replace("|Descripcion|", envio.Descripcion);
                    _body = _body.Replace("|Nombre|", nombre);
                    _body = _body.Replace("|Fecha|", fechaInicio);
                    _body = _body.Replace("|Hora|", horaInicio);

                    try
                    {
                        sendMailDestinatarioDRM(string.Empty, _mailTo, _body, _asunto, false, true, _logo);

                        if (!envio.isPublishing)
                            if (usuario != null && !usuario.CredencialesEnviadas)
                                _usuarioManager.CredencialesEnviadas(usuario.Email);

                        nm.ActualizarDestinatarioEnviado(IdDestinatario, IdEnvio, true);
                        nm.Update(_idNotificacion, true, _mailTo, null, DateTime.Now);
                    }
                    catch (Exception ex)
                    {
                        var log = new LogErrorDRM
                        {
                            Fecha = DateTime.Now,
                            MensajeError = ex.Message,
                            StackTrace = ex.StackTrace,
                            TipoExcepcion = Convert.ToInt32(LogError.TipoError.DESTINATARIO),
                            Mail = _mailTo,
                            IdEnvio = IdEnvio,
                            UserName = _mailTo
                        };
                        _logManagerDRM.Insert(log);
                        nm.ActualizarDestinatarioEnviado(IdDestinatario, IdEnvio, false);
                    }
                }
                catch (Exception exception)
                {
                    log("Método: NotificarDestinatariosEnvioDRM - Error: Error al procesar el destinatario '"
                        + row["UserName"] + "' del envio " + row["IdEnvio"] + " Excepción: " + exception.Message);
                }

            }
        }

        private static string getPrimerHora(string horaInicio)
        {
            if (!string.IsNullOrEmpty(horaInicio))
            {
                string[] horarioCorrecto = horaInicio.Split(new char[] { ' ' });
                horaInicio = (horarioCorrecto.Count() > 0) ? horarioCorrecto.First() : horaInicio;
            }
            return horaInicio;
        }

        void NotificarDestinatariosEnvioxMateria()
        {
            var nm = new NotificacionDestinatarioManager();
            var _usuarioManager = new UsuarioManager();

            foreach (DataRow row in nm.GetNotificacionesDestinatarioxMateria(ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower()).Rows)
            {
                try
                {
                    var mm = new MailManager();
                    int _idNotificacion = int.Parse(row["Id"].ToString());
                    string programa = row["Programa"].ToString();
                    string link = ConfigurationManager.AppSettings["URL_FRONT_END"];
                    string _mailTo = row["EMail"].ToString();
                    string nombre = row["Nombre"].ToString();
                    string modulo = row["Modulo"].ToString();
                    string materia = row["Materia"].ToString();
                    string ADNickName = row["ADNickName"].ToString().ToLower();
                    string TipoDocumento = row["TipoDocumento"].ToString();
                    string Documento = row["Documento"].ToString();
                    int IdEnvio = Convert.ToInt32(row["IdEnvio"].ToString());
                    int IdDestinatario = Convert.ToInt32(row["IdDestinatario"].ToString());
                    string _asunto = String.Empty;
                    string _body = String.Empty;

                    if (string.Equals(ADNickName, ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower(), StringComparison.CurrentCultureIgnoreCase)) continue;

                    var usuario = _usuarioManager.Get(ADNickName);

                    if (usuario != null)
                    {
                        if (usuario.CredencialesEnviadas)
                        {
                            _asunto = mm.GetHead(false);
                            _body = mm.GetBody(false).Replace("#", link);
                        }
                        else
                        {
                            _asunto = mm.GetHead(true);
                            _body = mm.GetBody(true).Replace("#", link);
                            _body = _body.Replace("|Usuario|", usuario.ADNickName);
                            _body = _body.Replace("|Password|", Encryptation.Decrypt(usuario.Password));
                        }
                    }
                    else
                    {
                        _asunto = mm.GetHead(false);
                        _body = mm.GetBody(false).Replace("#", link);
                    }

                    _asunto = _asunto.Replace("|Programa|", programa);
                    _asunto = _asunto.Replace("|Modulo|", modulo);
                    _asunto = _asunto.Replace("|Materia|", materia + "-");

                    _body = _body.Replace("|Programa|", programa);
                    _body = _body.Replace("|Nombre|", nombre);
                    _body = _body.Replace("|Modulo|", modulo);
                    _body = _body.Replace("|Materia|", materia);

                    try
                    {
                        sendMailDestinatario(string.Empty, _mailTo, _body, _asunto, true, false, false);
                        if (usuario != null && !usuario.CredencialesEnviadas)
                            _usuarioManager.CredencialesEnviadas(usuario.ADNickName);
                        nm.ActualizarDestinatarioEnviado(IdDestinatario, IdEnvio, true);
                        nm.Update(_idNotificacion, true, _mailTo, null, DateTime.Now);
                    }
                    catch (Exception ex)
                    {
                        var log = new LogError
                        {
                            Fecha = DateTime.Now,
                            MensajeError = ex.Message,
                            StackTrace = ex.StackTrace,
                            TipoExcepcion = Convert.ToInt32(LogError.TipoError.DESTINATARIO),
                            Mail = _mailTo,
                            Documento = Documento,
                            TipoDocumento = TipoDocumento,
                            IdEnvio = IdEnvio,
                            Programa = programa,
                            Modulo = modulo,
                            ADNickName = ADNickName
                        };
                        _logManager.Insert(log);
                        nm.ActualizarDestinatarioEnviado(IdDestinatario, IdEnvio, false);
                    }
                }
                catch (Exception exception)
                {
                    log("Método: NotificarDestinatariosEnvioxMateria - Error: Error al procesar el destinatario "
                        + row["ADNickName"] + " del envio " + row["IdEnvio"] + " Excepción: " + exception.Message);
                }
            }
        }

        void NotificarSecretariasEnvio()
        {
            var nm = new NotificacionSecretariaManager();
            foreach (DataRow row in nm.GetNotificacionesSecretaria().Rows)
            {
                try
                {
                    var mm = new MailManager();
                    int _idNotificacion = int.Parse(row["Id"].ToString());
                    int _idNotificacionEnvio = int.Parse(row["IdEnvio"].ToString());
                    string comentario = row["Comentario"].ToString();
                    string _mailTo = row["EMail"].ToString();
                    string _nickAD = row["NombreAD"].ToString();
                    string _asunto = "PreAprobacion envio: " + _idNotificacionEnvio;
                    string _body = "Se requiere pre aprobacion del envio: " + _idNotificacionEnvio + " Comentario: " + comentario;
                    if (String.IsNullOrEmpty(_mailTo))
                    {
                        throw new Exception("El mail de la secretaria: " + _nickAD + " está en blanco o es nulo, no se puede enviar la notificación");
                    }
                    sendMail(string.Empty, _mailTo, _body, _asunto, true);
                    nm.ActualizarEnvioNotificacion(_idNotificacion);
                }
                catch (Exception ex)
                {
                    log("Método: NotificarSecretariasEnvio - Error: Error al procesar la notificación con id "
                        + row["Id"] + " del envio " + row["IdEnvio"] + ",Mail Secretaria:" + row["EMail"] + ",Nick AD Secretaria:" + row["NombreAD"] + ", Excepción: " + ex.Message);
                }
            }
        }

        void sendMailEnvioRechazado(string mailto, string body, string subject)
        {
                MailMessage _mail = new MailMessage();
                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

                LinkedResource warningImage = new LinkedResource(ConfigurationManager.AppSettings["URL_IMAGEN_ENVIO_RECHAZADO"]);
                warningImage.ContentId = "alertImage";
                htmlView.LinkedResources.Add(warningImage);

                string[] mailsTo = mailto.Split('|');
                foreach (string mail in mailsTo)
                {
                    _mail.To.Add((new MailAddress(mail)));
                }

                //Add view to the Email Message
                _mail.AlternateViews.Add(htmlView);

                _mail.From = new MailAddress(GetConfigValue(ConfiguracionKey.MAIL_FROM_MATERIALDIGITAL), GetConfigValue(ConfiguracionKey.MAIL_FROM_MDIGITAL_DISPLAY_NAME));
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
        void sendMail(string url, string mailto, string body, string subject, bool sendCCO, bool isMaterialDigital)
        {
            MailMessage _mail = new MailMessage();
            string[] mailsTo = mailto.Split('|');
            foreach (string mail in mailsTo)
            {
                _mail.To.Add((new MailAddress(mail)));
            }

            _mail.From = isMaterialDigital
                ? new MailAddress(GetConfigValue(ConfiguracionKey.MAIL_FROM_MATERIALDIGITAL), GetConfigValue(ConfiguracionKey.MAIL_FROM_MDIGITAL_DISPLAY_NAME))
                : new MailAddress(GetConfigValue(ConfiguracionKey.MAIL_FROM), GetConfigValue(ConfiguracionKey.MAIL_FROM_DISPLAY_NAME));

            _mail.Subject = subject;
            _mail.IsBodyHtml = true;
            _mail.Body = body;
            _mail.ReplyToList.Add(GetConfigValue(ConfiguracionKey.MAIL_REPLY_TO));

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
            sendMail(url, mailto, body, subject, true, isMaterialDigital);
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
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

            LinkedResource theEmailImage = new LinkedResource(ConfigurationManager.AppSettings["URL_IMAGEN_MAIL"]);
            theEmailImage.ContentId = "myImageID";
            htmlView.LinkedResources.Add(theEmailImage);

            string[] mailsTo = mailto.Split('|');
            foreach (string mail in mailsTo)
            {
                _mail.To.Add((new MailAddress(mail)));
            }

            _mail.AlternateViews.Add(htmlView);
            _mail.From = new MailAddress(GetConfigValue(ConfiguracionKey.MAIL_FROM_MATERIALDIGITAL), GetConfigValue(ConfiguracionKey.MAIL_FROM_MDIGITAL_DISPLAY_NAME));
            _mail.Subject = subject;
            _mail.IsBodyHtml = true;
            _mail.Body = body;
            _mail.ReplyToList.Add(GetConfigValue(ConfiguracionKey.MAIL_REPLY_TO));

            SmtpClient _send = new SmtpClient();
            _send.Send(_mail);
        }

        #endregion private methods
    }
}
