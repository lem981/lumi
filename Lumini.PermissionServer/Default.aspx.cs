using System;
using System.Collections.Generic;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using System.Configuration;
using System.IO;


namespace Lumini.PermissionServer
{
    public partial class _Default : System.Web.UI.Page
    {
        string IDDRM { get { return GetQueryStringValue("DocumentID"); } }
        string USER { get { return GetQueryStringValue("Username"); } }
        string PASS { get { return GetQueryStringValue("Userpass"); } }
        string SERVICEID { get { return GetQueryStringValue("ServiceID"); } }
        string DOCUMENTID { get { return GetQueryStringValue("DocumentID"); } }
        string CODE { get { return "f8385a1a065cdb55bf2348d612999011"; } }
        string STAMP { get { return GetQueryStringValue("Stamp"); } }
        int COPIES { get { return (!GetQueryStringValue("Count").Equals(string.Empty)) ? int.Parse(GetQueryStringValue("Count")) : 0; } }
        bool ISFILEOPEN { get { return (GetQueryStringValue("DocPathUrl") == null) ? false : true; } }
        string OFFLINEFAIL { get { return GetQueryStringValue("OfflineFail"); } }
        string OFFLINEPRINTS { get { return GetQueryStringValue("OfflinePrints"); } }
        string OFFLINEOPENS { get { return GetQueryStringValue("OfflineOpens"); } }
        string OFFLINEEXPIRE { get { return GetQueryStringValue("OfflineExpire"); } }
        string Ident3ID { get { return GetQueryStringValue("Ident3ID"); } }
        string Ident4ID { get { return GetQueryStringValue("Ident4ID"); } }
        string info { get { return GetQueryStringValue("info"); } }
        int permisosUsuariocalidad = System.Convert.ToInt32(ConfigurationManager.AppSettings["PERMISOS_USUARIO_CALIDAD"].ToString());
        int permisosUsuarioFull = System.Convert.ToInt32(ConfigurationManager.AppSettings["PERMISOS_USUARIO_FULL"].ToString());

        protected void Page_Load(object sender, EventArgs e)
        {
            string _retVal = string.Empty;

            if (Request.Params["Request"] != null && Request.Params["Request"].ToString().Equals("Setting"))
            {
                _retVal = "RetVal=0&Error=Unsupported Request";
                Response.ContentType = "text/html";
                Response.Charset = "iso-8859-1";
                Response.Write(_retVal);
                return;
            }


            //Si estoy recibiendo notificaciones desde OPN de documento cerrado o página vista, entonces no retorno nada:
            if (info != "")
                return;

            int idMaterial = 0;
            if (Request.Params["OSType"] != null && Request.Params["OSType"].ToString().Trim().ToLower().Equals("ios"))
            {
                if (Request.Params["UserName"] == null && Request.Params["UserPass"] == null)
                {
                    //_retVal = "RetVal=0&Reason=XAuthent&SwitchTo=Dialog&UserName=&UserPass=&NotifyPages=false&Stamp=" + STAMP;
                    _retVal = "RetVal=0&Error=Unsupported Request";
                    Response.ContentType = "text/html";
                    Response.Charset = "iso-8859-1";
                    Response.Write(_retVal);
                    return;
                }
                else
                {
                    AuthenticationManager adAuth = new AuthenticationManager(ConfigurationManager.AppSettings["ADPATH"]);
                    try
                    {
                        if (true == adAuth.IsAuthenticated(Request.Params["UserName"].ToString(), Request.Params["UserPass"].ToString()))
                        {
                            idMaterial = System.Convert.ToInt32(DOCUMENTID);
                            string userIpad = Request.Params["UserName"].ToString();

                            if (userIpad.ToLower().Equals("materialacademico"))
                            {
                                _retVal = string.Format("RetVal=1&ServId={0}&Stamp={1}&DocuId={2}&Perms={3}&Code={4}&BlockScreenshot=true&NotifyPages=false&markwater=type=view,template=header,align=center,fontname=Helvetica,fontsize=8,fillcolor=0.501961-0.501961-0.501961,text=Esta copia es de uso exclusivo para CALIDAD. IAE Business School. Todos los derechos se encuentran reservados.", SERVICEID, STAMP, DOCUMENTID, permisosUsuariocalidad, CODE);
                                Response.ContentType = "text/html";
                                Response.Charset = "iso-8859-1";
                                Response.Write(_retVal);
                                return;
                            }

                            DestinatarioManager _destinatarioIPADManager = new DestinatarioManager();
                            PermisoManager _permisoManager = new PermisoManager();

                            Destinatario _destinatario = new Destinatario();
                            try
                            {
                                _destinatario = _destinatarioIPADManager.GetByUserName(userIpad);
                                if (!_destinatario.Activo)
                                {
                                    _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["USUARIO_INACTIVO_IPAD"].ToString();
                                    Response.ContentType = "text/html";
                                    Response.Charset = "iso-8859-1";
                                    Response.Write(_retVal);
                                    return;
                                }
                            }
                            catch (Exception iex)
                            {
                                Exception ex = new Exception("RetVal=0&Error=" + ConfigurationManager.AppSettings["DESTINATARIO_DENEGADO_IPAD"].ToString(), iex);
                                ex.Source = "DRM";
                                throw ex;
                            }

                            List<Permiso> _permisos = _permisoManager.GetFromDestinatario(_destinatario);
                            if (_permisos.Count.Equals(0))
                            {
                                _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["PERMISOS_NOENCONTRADOS_IPAD"].ToString();
                                Response.ContentType = "text/html";
                                Response.Charset = "iso-8859-1";
                                Response.Write(_retVal);
                                return;
                            }
                            MaterialManager _materialManager = new MaterialManager();
                            EnvioManager _envioManager = new EnvioManager();
                            Validation _validation = new Validation();

                            string[] gruposUsuario = AuthenticationManager.GetGroups(userIpad).Split(char.Parse("|"));
                            bool usuarioGenerico = false;
                            for (int i = 0; i < gruposUsuario.Length; i++)
                            {
                                if (gruposUsuario[i].Contains(ConfigurationManager.AppSettings["GRUPO_USUARIOGENERICO"].ToString()))
                                {
                                    usuarioGenerico = true;
                                    break;
                                }
                            }

                            foreach (Permiso _permiso in _permisos)
                            {
                                Material _material = _materialManager.GetByID(_permiso.IdMaterial);
                                if (_material.IdSiplac == idMaterial)
                                {
                                    Envio _envio = _envioManager.GetFromID(_permiso.IdEnvio);
                                    // Valida todos los permisos de usuarios, en caso de error, sale por Catch y dentro del catch muestra el error
                                    // que corresponda a la validación que no fue superada:
                                    _retVal = _validation.validate(_permisoManager, _permiso, _material, _destinatario, _envio, COPIES, SERVICEID, DOCUMENTID, CODE, STAMP, usuarioGenerico, OFFLINEFAIL, OFFLINEPRINTS, OFFLINEOPENS, OFFLINEEXPIRE);
                                    //_retVal = "RetVal=2&ServId=" + SERVICEID + "&DocuId=" +  DOCUMENTID + "&Stamp=" + STAMP + "&Code=" + CODE  + "&Perms=65&OfflineExpire=1d";
                                    //_retVal = "RetVal=2&ServId=" + SERVICEID + "&Ident3ID=" + Ident3ID + "&Ident4ID=" + Ident4ID + "&DocuId=" + DOCUMENTID + "&Perms=101&Code=" + CODE + "&OfflinePrints=20&OfflineExpire=2014/02/15 15:53:00&OfflineOpens=4";
                                    _permisoManager.InsertOrUpdate(_permiso);
                                    Response.ContentType = "text/html";
                                    Response.Charset = "iso-8859-1";
                                    Response.Write(_retVal);
                                    return;
                                }
                            }

                            //no tuvo permisos, entonces muestro un error:
                            _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["PERMISOS_INVALIDOS_IPAD"].ToString();
                            Response.ContentType = "text/html";
                            Response.Charset = "iso-8859-1";
                            Response.Write(_retVal);
                            return;
                        }
                        else
                        {
                            //El usuario no pudo loguarse correctamente, entonces muestro el error de login:
                            _retVal = "RetVal=0&Reason=BadUserPwd&Error=" + ConfigurationManager.AppSettings["LOGIN_FALLIDO_IPAD"].ToString();
                            Response.ContentType = "text/html";
                            Response.Charset = "iso-8859-1";
                            Response.Write(_retVal);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!ex.Source.Equals("DRM"))
                            _retVal = "RetVal=0&Error=Hubo un problema en el sistema, reintente más tarde.";
                        else
                            _retVal = ex.Message;

                        if (ex.InnerException != null)
                        {
                            //logueo el error en detalle:
                            Log(ex.InnerException.Message, ex.InnerException.StackTrace);
                        }


                        Response.ContentType = "text/html";
                        Response.Charset = "iso-8859-1";
                        Response.Write(_retVal);
                        return;
                    }
                }
            }

            if (Request.Params["DocPathUrl"] != null && Request.Params["DocPathUrl"].ToString().Contains("MaterialDigitalMostrarArchivo.aspx"))
            {
                _retVal = string.Format("RetVal=1&ServId={0}&Stamp={1}&DocuId={2}&Perms={3}&Code={4}&BlockScreenshot=true&NotifyPages=false&markwater=type=view,template=header,align=center,fontname=Helvetica,fontsize=8,fillcolor=0.501961-0.501961-0.501961,text=Esta copia es de uso exclusivo para CPGD. IAE Business School. Todos los derechos se encuentran reservados.", SERVICEID, STAMP, DOCUMENTID, 61, CODE);
                Response.ContentType = "text/html";
                Response.Charset = "iso-8859-1";
                Response.Write(_retVal);
                return;
            }


            _retVal = string.Format("RetVal=2&ServId={0}&Stamp={1}&DocuId={2}&Perms={3}&Code={4}&OfflinePrints=-1&OfflineExpire=never&OfflineOpens=-1&BlockScreenshot=true&NotifyPages=false&markwater=type=view,template=header,align=center,fontname=Helvetica,fontsize=8,fillcolor=0.501961-0.501961-0.501961,text=Este material es de uso exclusivo para Programas del IAE Business School. Todos los derechos se encuentran reservados.", SERVICEID, STAMP, DOCUMENTID, permisosUsuarioFull, CODE);
            Response.ContentType = "text/html";
            Response.Charset = "iso-8859-1";
            Response.Write(_retVal);
            return;

            /*
            HttpCookie authCookie;
            if (Request.Params["fileopen"] != null)
                authCookie = new HttpCookie("fileopen", Request.Params["fileopen"].ToString());
            else
            {
                if (Request.Params["Session"] != null)
                    authCookie = new HttpCookie("fileopen", Request.Params["Session"].ToString());
                else
                    authCookie = null;
            }


            if (null == authCookie || authCookie.Value == "Unknown" || string.IsNullOrEmpty(authCookie.Value))
            {
                _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["SESSION_EXPIRADA_PC"].ToString();
                Response.ContentType = "text/html";
                Response.Charset = "iso-8859-1";
                Response.Write(_retVal);
                return;
            }

            try
            {
                idMaterial = Convert.ToInt32(DOCUMENTID);
                var userNameAndEnvioId = Desencriptar(authCookie.Value);
                var usuarioLogueado = userNameAndEnvioId.Split('|')[0];

                if (usuarioLogueado.ToLower().Equals("materialacademico"))
                {
                    _retVal = string.Format("RetVal=1&ServId={0}&Stamp={1}&DocuId={2}&Perms={3}&Code={4}&BlockScreenshot=true&NotifyPages=false&markwater=type=view,template=header,align=center,fontname=Helvetica,fontsize=8,fillcolor=0.501961-0.501961-0.501961,text=Esta copia es de uso exclusivo para CALIDAD. IAE Business School. Todos los derechos se encuentran reservados.", SERVICEID, STAMP, DOCUMENTID, permisosUsuariocalidad, CODE);
                    Response.ContentType = "text/html";
                    Response.Charset = "iso-8859-1";
                    Response.Write(_retVal);
                    return;
                }

                var idEnvio = Convert.ToInt32(userNameAndEnvioId.Split('|')[1]);
                DestinatarioManager _destinatarioManager = new DestinatarioManager();
                EnvioManager _envioManager = new EnvioManager();
                PermisoManager _permisoManager = new PermisoManager();
                Destinatario _destinatario = new Destinatario();
                try
                {
                    _destinatario = _destinatarioManager.GetByUserAndEnvio(usuarioLogueado, idEnvio);
                    if (!_destinatario.Activo)
                    {
                        _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["USUARIO_INACTIVO_PC"].ToString();
                        Response.ContentType = "text/html";
                        Response.Charset = "iso-8859-1";
                        Response.Write(_retVal);
                        return;
                    }
                }
                catch(Exception iex)
                {
                    Exception ex = new Exception("RetVal=0&Error=" + ConfigurationManager.AppSettings["DESTINATARIO_DENEGADO_PC"].ToString(), iex);
                    ex.Source = "DRM";
                    
                    throw ex;
                }

                Envio _envio = _envioManager.GetFromID(idEnvio);
                List<Permiso> _permisos = _permisoManager.GetList(_destinatario, _envio);
                if (_permisos.Count.Equals(0))
                {
                    _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["PERMISOS_NOENCONTRADOS_PC"].ToString();
                    Response.ContentType = "text/html";
                    Response.Charset = "iso-8859-1";
                    Response.Write(_retVal);
                    return;
                }

                MaterialManager _materialManager = new MaterialManager();
                Validation _validation = new Validation();
                string[] gruposUsuario = AuthenticationManager.GetGroups(usuarioLogueado).Split(char.Parse("|"));
                bool usuarioGenerico = false;
                for (int i = 0; i < gruposUsuario.Length; i++)
                {
                    if (gruposUsuario[i].Contains(ConfigurationManager.AppSettings["GRUPO_USUARIOGENERICO"].ToString()))
                    {
                        usuarioGenerico = true;
                        break;
                    }
                }


                foreach (Permiso _permiso in _permisos)
                {
                    Material _material = _materialManager.GetByID(_permiso.IdMaterial);
                    if (_material.IdSiplac == idMaterial)
                    {
                        //valido la cantidad de aperturas, fecha de caducidad, impresiones, marca de agua y si permite copia local o no:
                        _retVal = _validation.validate(_permisoManager, _permiso, _material, _destinatario, _envio, COPIES, SERVICEID, DOCUMENTID, CODE, STAMP, usuarioGenerico, OFFLINEFAIL, OFFLINEPRINTS, OFFLINEOPENS, OFFLINEEXPIRE);
                        _permisoManager.InsertOrUpdate(_permiso);
                        Response.ContentType = "text/html";
                        Response.Charset = "iso-8859-1";
                        Response.Write(_retVal);
                        return;
                    }
                }

                //no tuvo permisos, entonces muestro un error:
                _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["PERMISOS_INVALIDOS_PC"].ToString();
                Response.ContentType = "text/html";
                Response.Charset = "iso-8859-1";
                Response.Write(_retVal);
                return;
            }
            catch(Exception ex)
            {
                if (!ex.Source.Equals("DRM"))
                {
                    _retVal = "RetVal=0&Error=" + ConfigurationManager.AppSettings["ERROR_INESPERADO_PC"].ToString();
                    Log(ex.Message, ex.StackTrace);
                }
                else
                    _retVal = ex.Message;
                if (ex.InnerException != null)
                {
                    //logueo el error en detalle:
                    Log(ex.InnerException.Message, ex.InnerException.StackTrace);
                }

                Response.ContentType = "text/html";
                Response.Charset = "iso-8859-1";
                Response.Write(_retVal);
                return;
            }
            */
        }

        string GetQueryStringValue(string value)
        {
            return (Request.QueryString[value] != null) ? Request.QueryString[value] : (Request.Params[value] != null) ? Request.Params[value] : string.Empty;
        }

        public void Log(string message, string stackTrace)
        {



            string LOG_PATH = System.Configuration.ConfigurationManager.AppSettings["PATH_LOG"];
            string logFile = LOG_PATH + "\\LogPermissionServer-" + DateTime.Now.Date.ToString("dd-MM-yy") + ".txt";
            message = string.Format("[Fecha Hora:{0}]\n Message:{1}\n", DateTime.Now.ToString(), message);
            if (File.Exists(logFile))
            {
                StreamReader _stRead = new StreamReader(logFile);
                IList<string> _str = new List<string>();
                string _linea;
                while ((_linea = _stRead.ReadLine()) != null)
                    _str.Add(_linea);

                _stRead.Close();

                StreamWriter _writerFile = new StreamWriter(logFile);
                foreach (string _s in _str)
                    _writerFile.WriteLine(_s);

                _writerFile.WriteLine("Error: " + message);
                _writerFile.WriteLine("Stack Trace: " + stackTrace);
                _writerFile.Close();
            }
            else
            {
                TextWriter _sr = new StreamWriter(logFile);
                _sr.WriteLine("Error: " + message);
                _sr.WriteLine("Stack Trace: " + stackTrace);
                _sr.Close();
            }

        }
    }
}