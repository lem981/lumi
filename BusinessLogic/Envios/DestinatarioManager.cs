using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Data;
using Lumini.BusinessLogic.Security;
using Lumini.Common;
using System.Configuration;
using Lumini.DataAccess.InterfaceCRMWs;
using Lumini.BusinessEntities;
using Newtonsoft.Json;
using System.Security.Cryptography;

namespace Lumini.BusinessLogic.Envios
{
    public class DestinatarioManager
    {
        private DestinatarioDataAccess _destinatarioDataAccess = new DestinatarioDataAccess();
        private UsuarioManager _usuarioManager = new UsuarioManager();
        private SecurityManager _securityManager = new SecurityManager();
        private NotificacionOperativaManager _notificacionOperativaManager = new NotificacionOperativaManager();

        private string usuarioCalidad = ConfigurationSettings.AppSettings["USUARIO_CALIDAD"].ToString().ToLower();

        private InterfaceCRMSoapClient InterfaceCRM = new InterfaceCRMSoapClient();

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="userName"></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public Destinatario GetByUserName(string userName)
        {
            var d = _destinatarioDataAccess.GetByUserName(userName);
            d.SetGuardado();
            return d;
        }

        /// <param name="password"></param>
        public string GetPassword(string password)
        {
            if (!string.IsNullOrEmpty(password))
                return Common.Encryptation.Decrypt(password);
            else
                return password;
                
        }

        /// <param name="password"></param>
        public string EncryptPassword(string password)
        {
            if (!string.IsNullOrEmpty(password))
                return Common.Encryptation.Encrypt(password);
            else
                return password;
        }

        /// <summary>
        /// Busca y setea el ADNickName de un usuario buscándolo en el AD por [Tipo] y [Numero de Documento]. 
        /// En caso de no encontrarlo en el AD, setea la Propiedad ADNickName del Destinatario en NULL
        /// </summary>
        /// <param name="destinatario"></param>
        public void SetADNickName(Destinatario destinatario)
        {
            int idTipoDocumento = GetTipoDocumentoId(destinatario);
            string aDnickName = new SecurityManager().GetUserLogonByDocumento(idTipoDocumento, destinatario.Documento, false);
            destinatario.ADNickName = ((!String.IsNullOrEmpty(aDnickName)) ? aDnickName : null);
        }

        /// <summary>
        /// Busca y setea el ADUserPrincipalName de un usuario buscándolo en el AD por [Tipo] y [Numero de Documento]. 
        /// En caso de no encontrarlo en el AD, setea la Propiedad ADPrincipalName del Destinatario en NULL
        /// </summary> 
        /// <param name="destinatario"></param>
        public void SetADUserPrincipalName(Destinatario destinatario)
        {
            int idTipoDocumento = GetTipoDocumentoId(destinatario);
            string aDUserPrincipalName = new SecurityManager().GetUserLogonByDocumentoUserPrincName(idTipoDocumento, destinatario.Documento, false);
            destinatario.ADNickName = ((!String.IsNullOrEmpty(aDUserPrincipalName)) ? aDUserPrincipalName : null);
        }
        private int GetTipoDocumentoId(Destinatario destinatario)
        {
            return _destinatarioDataAccess.GetTipoDocumentoId(destinatario.TipoDocumento);
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="idEnvio"></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public Destinatario GetByUserAndEnvio(string userName, int idEnvio)
        {
            var d = _destinatarioDataAccess.GetByUserAndEnvio(userName, idEnvio);
            d.SetGuardado();
            return d;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="destinatario">El atributo Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public Destinatario Get(Destinatario destinatario)
        {
            var d = _destinatarioDataAccess.Get(destinatario);
            d.SetGuardado();
            return d;
        }

        /// <summary>
        /// Obtiene Destinatarios de Base de Datos y del CRM de un envío en particular. También marca como para "Eliminar" aquellos
        /// Destinatarios que están grabados en la base de datos pero no están viniendo desde el CRM.
        /// </summary>
        /// <param name="envio"></param>
        /// <returns></returns>
        public List<Destinatario> GetList(Envio envio)
        {
            List<Destinatario> destinatarios = _destinatarioDataAccess.GetList(envio);

            if (destinatarios == null)
                return null;

            destinatarios.ForEach(d => d.SetGuardado());

            if (envio.IdMateria == -1)
                new CrmManager().GetParticipantesByProgramaId(envio.IdPrograma, destinatarios);
            else
                new CrmManager().GetParticipanteByMatId(envio.IdMateria.ToString(), Convert.ToInt32(envio.Edicion), destinatarios);

            return destinatarios;
        }

        /// <summary>
        /// Obtiene Destinatarios de Base de Datos.
        /// </summary>
        /// <returns></returns>
        public List<Destinatario> GetListMigracionUsuarios(string usuarioCalidad)
        {
            List<Destinatario> destinatarios = _destinatarioDataAccess.GetListMiracionUsuarios(usuarioCalidad);
           
            if (destinatarios == null)
                return null;

            return destinatarios;
        }

        /// <summary>
        /// Obtiene los equipos del envio
        /// </summary>
        /// <param name="envio"></param>
        /// <returns></returns>
        public List<Destinatario> GetListPersistidos(Envio envio)
        {
            var destinatarios = _destinatarioDataAccess.GetList(envio);
            destinatarios.ForEach(d => d.SetGuardado());
            return destinatarios;
        }

        /// <summary>
        /// Obtiene solo aquellos destinatarios que se encuentran en la BD de Lumini.
        /// </summary>
        /// <param name="envio"></param>
        /// <returns></returns>
        public List<Equipo> GetAllEquipos(Envio envio)
        {
            var equipos = _destinatarioDataAccess.GetAllEquipos(envio);
           
            return equipos;
        }

        /// <summary>
        /// Verifica que los Destinatarios tengan cargados los siguientes datos:
        /// TipoDocumento
        /// NumeroDocumento
        /// Mail
        /// Que no se encuentre repetido el Destinatario en el envío.
        /// </summary>
        /// <param name="destinatarios"></param>
        public void ValidarDestinatarios(List<Destinatario> destinatarios)
        {
            foreach (var destinatario in destinatarios)
            {
                if (String.IsNullOrEmpty(destinatario.Apellido))
                    throw new ArgumentException("El destinatario " + destinatario.Nombre + " no tiene apellido");

                if (String.IsNullOrEmpty(destinatario.Nombre))
                    throw new ArgumentException("El destinatario " + destinatario.Apellido + " no tiene nombre");

                if (String.IsNullOrEmpty(destinatario.Documento) )
                    throw new ArgumentException("El destinatario "+ destinatario.Nombre + " " + destinatario.Apellido +" no tiene número de documento");

                if (String.IsNullOrEmpty(destinatario.TipoDocumento))
                    throw new ArgumentException("El destinatario " + destinatario.Nombre + " " + destinatario.Apellido + " no tiene tipo de documento");

                if (String.IsNullOrEmpty(destinatario.EMail) )
                    throw new ArgumentException("El destinatario " + destinatario.Nombre + " " + destinatario.Apellido + " no tiene dirección de correo electrónico");

                if (destinatarios.Count(d => d.Documento.Equals(destinatario.Documento) && d.TipoDocumento.Equals(destinatario.TipoDocumento) && !d.EnEliminacion) > 1)
                    throw new ArgumentException("El documento de tipo: " + destinatario.TipoDocumento + " y numero " + destinatario.Documento + " se encuentra repetido");

                if (!destinatario.EmailVerificado)
                    throw new ArgumentException("El destinatario " + destinatario.Nombre + " " + destinatario.Apellido + " tiene un e-mail invalido");
            }
        }

        /// <summary>
        /// Verifica  Destinatario tengan cargados los siguientes datos:
        /// TipoDocumento
        /// NumeroDocumento
        /// Mail
        /// Que no se encuentre repetido el Destinatario en el envío.
        /// </summary>
        /// <param name="destinatario"></param>
        /// <param name="destinatarios"></param>
        public void ValidarDestinatario(Destinatario destinatario, List<Destinatario> destinatarios)
        {
            if (String.IsNullOrEmpty(destinatario.Nombre))
                throw new ArgumentNullException("El destinatario " + destinatario.Apellido + " no tiene nombre");

            if (String.IsNullOrEmpty(destinatario.Apellido))
                throw new ArgumentNullException("El destinatario " + destinatario.Nombre + " no tiene apellido");

            if (String.IsNullOrEmpty(destinatario.Documento))
                throw new ArgumentNullException("El destinatario " + destinatario.Nombre + " " + destinatario.Apellido + " no tiene número de documento");

            if (String.IsNullOrEmpty(destinatario.TipoDocumento))
                throw new ArgumentNullException("El destinatario " + destinatario.Nombre + " " + destinatario.Apellido + " no tiene tipo de documento");

            if (String.IsNullOrEmpty(destinatario.EMail))
                throw new ArgumentNullException("El destinatario " + destinatario.Nombre + " " + destinatario.Apellido + " no tiene dirección de correo electrónico");

            if (destinatarios.Count(d => d.Documento.Equals(destinatario.Documento) && d.TipoDocumento.Equals(destinatario.TipoDocumento) && !d.EnEliminacion) > 1)
                throw new ArgumentNullException("El documento de tipo: " + destinatario.TipoDocumento + " y numero " + destinatario.Documento + " se encuentra repetido");
        }

        private static string TrimIsNotNull(string text) {
            return string.IsNullOrEmpty(text) ? text : text.Trim();
        }

        private static Destinatario TrimStringDestinatario(Destinatario destinatario) {
            Destinatario destinatarioReturn = destinatario;

            destinatarioReturn.TipoDocumento = TrimIsNotNull(destinatario.TipoDocumento);
            destinatarioReturn.Documento = TrimIsNotNull(destinatario.Documento);
            destinatarioReturn.Nombre = TrimIsNotNull(destinatario.Nombre);
            destinatarioReturn.SegundoNombre = TrimIsNotNull(destinatario.SegundoNombre);
            destinatarioReturn.Apellido = TrimIsNotNull(destinatario.Apellido);
            destinatarioReturn.Equipo = TrimIsNotNull(destinatario.Equipo);
            destinatarioReturn.IdSiebel = TrimIsNotNull(destinatario.IdSiebel);
            destinatarioReturn.EMail = TrimIsNotNull(destinatario.EMail);

            return destinatarioReturn;
        } 

        /// <summary>
        /// Inserta un objeto <see cref="Destinatario"/> en la base de datos.
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="destinatario">El objeto <see cref="Destinatario" /></param>
        public void InsertOrUpdate(Destinatario destinatario)
        {
            destinatario = TrimStringDestinatario(destinatario);
            if (destinatario.Guardado)
                //if (destinatario.Modified) // los destinatarios simpre se actualizan con los datos del CRM
                _destinatarioDataAccess.Update(destinatario);
            else
            {
                int id =  _destinatarioDataAccess.Insert(destinatario);
                new ReflectionManager().setIdInAllElements(destinatario, "IdDestinatario", id);
            }

            destinatario.SetUnModified();
            destinatario.SetGuardado();
        }

        public void Update(string userPrincipalName, string adNickName)
        {
            _destinatarioDataAccess.UpdateUsuario(userPrincipalName, adNickName);
        }



        /// <summary>
        /// Elimina un objeto <see cref="Destinatario"/> de la base de datos segun su primary key.
        /// <seealso cref="InsertOrUpdate"/>
        /// </summary>
        /// <param name="destinatario">El objeto <see cref="Destinatario" /></param>
        public void Delete(Destinatario destinatario)
        {
            var notificacionOperativa = _notificacionOperativaManager.GetPorDestinatario(destinatario);
            if (notificacionOperativa != null)
                _notificacionOperativaManager.Delete(notificacionOperativa);
            _destinatarioDataAccess.Delete(destinatario);

            var nm = new NotificacionDestinatarioManager();
            NotificarDestinatario notificacion = nm.GetNotificacion(destinatario);

            if (notificacion != null)
                nm.Delete(notificacion.Id);
        }

        /// <summary>
        /// Envía mails a los destinatarios del <see cref="Envio"/>.
        /// <seealso cref="InsertOrUpdate"/>
        /// </summary>
        /// <param name="envio">El objeto <see cref="Envio" /></param>
        public void EnviarMails(Envio envio)
        {
            var destinatarios = envio.Destinatarios;
            var nm = new NotificacionDestinatarioManager();

            foreach (var destinatario in destinatarios.FindAll(d => d.enviado == false && !String.IsNullOrEmpty(d.ADNickName) && (d.ADNickName.ToString().ToLower() != usuarioCalidad) && d.Activo && d.InformacionCredenciales && d.EmailVerificado))
            {
                NotificarDestinatario notificacion = nm.GetNotificacion(destinatario);
                if (notificacion == null)
                    nm.Insert(destinatario);
                else
                    nm.Update(notificacion.Id, false, destinatario.EMail, notificacion.FechaAlta, null);
            }
        }

        /// <summary>
        /// Retorna Verdadero cuando el Destinatario tuvo credenciales enviadas para algún Envio sin especificar cual
        /// </summary>
        /// <param name="adNickName"></param>
        /// <returns></returns>
        private bool CredencialesEnviadas(string adNickName)
        {
            if (!String.IsNullOrEmpty(adNickName))
            {
                var dest = _destinatarioDataAccess.CredencialesEnviadas(adNickName);
                return dest != null;
            }
            return false;
        }


        /// <summary>
        /// Obtiene y valida las credenciales del usuario que se encuentren grabadas en la Base de Datos.
        /// Si existen credenciales guardadas para un usuario el sistema verifica que se pueda loguear al AD utilizando los datos
        /// obtenidos y en el caso de no ser exito, prepara la eliminación de esas credenciales guardadas.
        /// </summary>
        /// <param name="destinatario"></param>
        public void CredencialesGuardadas(Destinatario destinatario)
        {
            if (!String.IsNullOrEmpty(destinatario.ADNickName))
            {
                if (destinatario.ADNickName.ToString().ToLower().Equals(usuarioCalidad))
                {
                    destinatario.InformacionCredenciales = true;
                    return;
                }
                
                bool validarCredenciales = _usuarioManager.VerificarCredencialesAD(destinatario.ADNickName) && !CredencialesEnviadas(destinatario.ADNickName);
                if (!validarCredenciales)
                    destinatario.Password = null;

                var usuario = _usuarioManager.Get(destinatario.ADNickName);
                if (usuario != null)
                {
                    
                    if (usuario.Password != null)
                    {
                        if (validarCredenciales)
                        {
                            destinatario.InformacionCredenciales = _usuarioManager.VerificarLogIn(usuario.ADNickName, Encryptation.Decrypt(usuario.Password));
                            if (!destinatario.InformacionCredenciales)
                                EliminarCredenciales(destinatario); 
                        }
                        else
                        {
                            //EliminarCredenciales(destinatario);//--->>
                            destinatario.InformacionCredenciales = true;
                        }
                    } 
                    else
                        destinatario.InformacionCredenciales = true;
                }
                else
                    destinatario.InformacionCredenciales = false;
            }
            else
                destinatario.InformacionCredenciales = false;
        }

        /// <param name="destinatarios"></param>
        public void ExisteInformacionCredenciales(List<Destinatario> destinatarios)
        {
            foreach (var d in destinatarios)
            {
                if (!String.IsNullOrEmpty(d.ADNickName))
                {
                    if (d.ADNickName.ToString().ToLower().Equals(usuarioCalidad))
                    {
                        d.InformacionCredenciales = true;
                        continue;
                    }

                    var usuario = _usuarioManager.Get(d.ADNickName);
                    if (usuario != null)
                    {
                        if (usuario.Password != null)
                            d.InformacionCredenciales = _usuarioManager.VerificarLogIn(usuario.ADNickName, Encryptation.Decrypt(usuario.Password));
                        else
                            d.InformacionCredenciales = true;
                    }
                    else
                    {
                        d.InformacionCredenciales = false;
                    }
                }
                else
                {
                    d.InformacionCredenciales = false;
                }
            }
        }

        /// <param name="destinatario"></param>
        public void EliminarCredenciales(Destinatario destinatario)
        {
            if (!String.IsNullOrEmpty(destinatario.ADNickName))
            {
                var usuario = _usuarioManager.Get(destinatario.ADNickName);
                if (usuario != null)
                    _usuarioManager.Delete(usuario);
            }
        }

        /// <param name="destinatarios"></param>
        public void ValidarMails(List<Destinatario> destinatarios)
        {
            foreach (var d in destinatarios)
                d.EmailVerificado = _usuarioManager.VerificarMail(d.EMail);
        }

        /// <summary>
        /// Valida que el mail del Destinatario tenga una Estructura de E-Mail válida.
        /// </summary>
        /// <param name="destinatario"></param>
        public void ValidarMail(Destinatario destinatario)
        {
            destinatario.EmailVerificado = _usuarioManager.VerificarMail(destinatario.EMail);
        }

        /// <summary>
        /// Dada una lista de destinarios, filtra los que estan marcados como "EnEliminacion", eliminandolos.
        /// </summary>
        /// <param name="destinatarios">Lista de destinarios a filtrar.</param>
        /// <returns>Lista de destinatarios filtrada.</returns>
        public List<Destinatario> FiltrarDestinatariosEliminados(IList<Destinatario> destinatarios)
        {
            var destFiltrados = new List<Destinatario>();
            foreach (var dest in destinatarios)
            {
                if (dest.EnEliminacion)
                    Delete(dest);
                else
                    destFiltrados.Add(dest);
            }

            return destFiltrados;
        }

        /// <summary>
        /// Actualiza el campo "Enviado" del destinatario.
        /// </summary>
        /// <param name="destinatario"></param>
        public void UpdateEnviado(Destinatario destinatario)
        {
            _destinatarioDataAccess.UpdateEnviado(destinatario);
            destinatario.SetUnModified();
            destinatario.SetGuardado();
        }

        public bool UpdateContactoCRM(Guid ContactId, string Json)
        {
            return InterfaceCRM.UpdateContact(ContactId, Json);
        }


        public Guid ObtenerUsuarioCRM(Destinatario destinatario)
        {
           return InterfaceCRM.ObtenerAlumnoGuidTipoNumeroDocumento(destinatario.TipoDocumento, destinatario.Documento);
        }

        /// <summary>
        /// Agregar Destinatario en AD
        /// </summary>
        /// <param name="destinatario"></param>
        /// /// <param name="envio"></param>
        public Destinatario AgregarDestinatarioAD(Destinatario destinatario, Envio envio)
        {
             return AgregarUsuarioAD(destinatario, envio);
        }

        /// <summary>
        /// Agregar Usuario en AD
        /// </summary>
        /// <param name="destinatario"></param>
        /// /// <param name="envio"></param>
        private Destinatario AgregarUsuarioAD(Destinatario destinatario, Envio envio)
        {
            try
            {
                SecurityEntity security = new SecurityEntity();
                //Destinatario Material Academico, no se mueve de OU
                if (destinatario.Nombre.ToUpper() == "MATERIAL" && (destinatario.Apellido.ToUpper() == "ACADÉMICO" || destinatario.Apellido.ToUpper() == "ACADEMICO"))
                    return destinatario;

                //Si no existe el GRUPO, se crea
                string nombreGrupo                  = _securityManager.GenerarNombreGrupo(envio.IdPrograma.ToString(), envio.Programa, envio.LineaPrograma, envio.TipoPrograma, envio.Edicion);
                List<string> ou                     = _securityManager.GenerarOU(envio.IdPrograma.ToString(), envio.Programa, envio.LineaPrograma, envio.TipoPrograma, envio.Edicion).ToList();
                List<string> organizationUnits      = new List<string> { "IAE", "ALUMNI", "USERS" };
                List<string> organizationUnitsGroup = new List<string> { "IAE", "ALUMNI", "GROUPS" };
                organizationUnits.AddRange(ou);


                /* Obtengo usuario en CRM */
                var destinatarioCRM = ObtenerUsuarioCRM(destinatario);
                bool contactoActualizado = false;

                /*Nombres sin quitar caracteres espaciales*/
                string Nombre           = destinatario.Nombre;
                string SegundoNombre    = destinatario.SegundoNombre;
                string Apellido         = destinatario.Apellido;

                bool existUsuario = false;

                if (string.IsNullOrEmpty(destinatario.ADNickName))
                    destinatario.ADNickName = _securityManager.GetADUserPrincipalName(destinatario.TipoDocumento, destinatario.Documento, destinatario.EMail);
                    
                string adNickName = _securityManager.GetADNickName(destinatario.TipoDocumento, destinatario.Documento, destinatario.EMail);

                if (!string.IsNullOrEmpty(destinatario.ADNickName))
                    existUsuario = _securityManager.ExisteUsuario(destinatario.ADNickName, destinatario.TipoDocumento, destinatario.Documento, destinatario.EMail);
                
                if (!_securityManager.ExisteGrupo(nombreGrupo))
                {
                    //creo el grupo en el AD
                    _securityManager.AgregarGrupo(nombreGrupo, organizationUnitsGroup.ToArray(), envio.LineaPrograma, envio.TipoPrograma, _securityManager.GenerarMailGrupo(envio.IdPrograma.ToString(), envio.Programa, envio.LineaPrograma, envio.TipoPrograma, envio.Edicion));
                }

                //creo la OU del programa en IAE -> ALUMNI -> USERS
                _securityManager.CrearOrganizationUnit(organizationUnits.ToArray());

                //Si existe el usuario lo muevo de OU
                if (existUsuario)
                {
                    string mail             = _securityManager.GetUsuarioMail(destinatario.ADNickName, destinatario.TipoDocumento, destinatario.Documento);
                    string company          = _securityManager.GetCompany(destinatario.ADNickName);

                    if (String.IsNullOrEmpty(mail))
                        throw new Exception("El atributo 'mail' del usuario encontrado" + destinatario.ADNickName + "en AD está vacío.");

                    if (!String.IsNullOrEmpty(destinatario.ADNickName) &&
                        (_securityManager.IsDomainIAE(destinatario.ADNickName) 
                        || _securityManager.IsCompanyUA(company) 
                        || _securityManager.IsDomainUA(mail)))
                    {
                        //Es personal IAE
                        //Es personal Austral
                        //Si se encuentra excluido no debe agregarlo al grupo.
                        if (!destinatario.Excluido)
                            _securityManager.AgregarUsuarioEnGrupo(destinatario.ADNickName, nombreGrupo);

                        contactoActualizado = UpdateContactoCRM(destinatarioCRM, JsonConvert.SerializeObject(new DestinatarioCRM{correoInstitucional = destinatario.ADNickName }));

                        return destinatario;
                    }

                    //Muevo de OU 
                    _securityManager.MoverUsuarioOU(destinatario.ADNickName, destinatario.TipoDocumento, destinatario.Documento, organizationUnits.ToArray(), destinatario.EMail);

                    //agrego usuario al grupo
                    //Si se encuentra excluido no debe agregarlo al grupo.
                    if (!destinatario.Excluido)
                        _securityManager.AgregarUsuarioEnGrupo(destinatario.ADNickName, nombreGrupo);

                    //
                    //Actualizar Usuario
                    //
                    destinatario.Nombre         = HelperString.EliminarCaracteresEspeciales(destinatario.Nombre);
                    destinatario.Apellido       = HelperString.EliminarCaracteresEspecialesExceptoApostrofes(destinatario.Apellido);
                    destinatario.SegundoNombre  = HelperString.EliminarCaracteresEspeciales(destinatario.SegundoNombre);
                    destinatario.EMail          = HelperString.EliminarCaracteresEspeciales(destinatario.EMail);

                    security.SAMAccountName     = adNickName;
                    security.givenName          = destinatario.Nombre;
                   
                    if (!string.IsNullOrEmpty(destinatario.SegundoNombre))
                        security.givenName      += " " + destinatario.SegundoNombre;
                        security.sn             = destinatario.Apellido;

                    //Si es mail alumni, no se lo actualiza.
                    if (_securityManager.IsMailAlumni(mail))
                    {
                        security.mail               = mail;
                        security.userPrincipalName = destinatario.ADNickName;
                    }
                    else 
                    {
                        security.mail               = _securityManager.GenerarMail(destinatario, envio.LineaPrograma, envio.TipoPrograma, envio.Programa, adNickName);
                        security.userPrincipalName  = _securityManager.GenerarUserPrincipalName(destinatario, envio.LineaPrograma, envio.TipoPrograma, envio.Programa, adNickName);
                    }

                    security.WWWHomePage            = destinatario.TipoDocumento + "#" + destinatario.Documento; 
                    security.userAccountControl     = SecurityManager.AccountActive;
                    security.userPassword           = SecurityManager.GenerarPassword(destinatario.Nombre, destinatario.Documento);
                    security.extensionAttribute2    = destinatario.EMail;
                    security.description            = nombreGrupo;

                    _securityManager.ActualizarUsuario(security, destinatario.ADNickName);

                    //actualizo el adnickname en la base de datos
                    destinatario.Nombre         = Nombre;
                    destinatario.SegundoNombre  = SegundoNombre;
                    destinatario.Apellido       = Apellido;

                    InsertOrUpdate(destinatario);

                    contactoActualizado = UpdateContactoCRM(destinatarioCRM, JsonConvert.SerializeObject(new DestinatarioCRM { correoInstitucional = security.userPrincipalName }));

                    return destinatario;
                }

                //Creo Usuario en AD
                //OU= Users -> Nombre Producto
                try
                {
                    security = _securityManager.GenerarUsuario(destinatario, envio.LineaPrograma, envio.TipoPrograma, envio.Programa, nombreGrupo);
                }
                catch (Exception ex)
                {
                    throw new Exception("[GenerarUsuario]: " + ex.Message);
                }   

                try
                {
                    _securityManager.AgregarUsuario(security, organizationUnits.ToArray());
                }
                catch (Exception ex)
                {
                    throw new Exception("[AgregarUsuario]: " + ex.Message);
                }

                try
                {
                    //agrego usuario al grupo
                    //Si se encuentra excluido no debe agregarlo al grupo.
                    if (!destinatario.Excluido)
                        _securityManager.AgregarUsuarioEnGrupo(security.userPrincipalName, nombreGrupo);
                }
                catch (Exception ex)
                {
                    throw new Exception("[AgregarUsuarioEnGrupo: " + ex.Message);
                }

                //actualizo el adnickname en la base de datos
                destinatario.Nombre         = Nombre.Trim();
                destinatario.SegundoNombre  = SegundoNombre.Trim();
                destinatario.Apellido       = Apellido.Trim();

                InsertOrUpdate(destinatario);

                contactoActualizado = UpdateContactoCRM(destinatarioCRM, JsonConvert.SerializeObject(new DestinatarioCRM { correoInstitucional = security.userPrincipalName }));

                return destinatario;
            }
            catch (Exception ex)
            {
                throw new Exception("<b>Error al crear el usuario en el AD:</b> " + " <br/>" +           
                                        "<b>Envio:</b> " + envio.IdEnvio + " <br/>" +
                                        "<b>Programa:</b> " + envio.Programa + " <br/>" +
                                        "<b>Modulo:</b> " + envio.Modulo + " <br/>" +
                                        "<b>Nombre:</b> " + destinatario.Nombre + " <br/>" +
                                        "<b>Seg. Nombre:</b> " + destinatario.SegundoNombre + " <br/>" +
                                        "<b>Apellido:</b> " + destinatario.Apellido + " <br/>" +
                                        "<b>Tipo Documento:</b> " + destinatario.TipoDocumento + " <br/>" +
                                        "<b>Documento:</b> " + destinatario.Documento + " <br/>" +
                                        "<b>Email:</b> " + destinatario.EMail + " <br/>" +
                                        "<b>Error:</b>  " + ex.Message);
            }           
        }



        /// <summary>
        /// Actualizar usuario en AD
        /// </summary>
        /// <param name="destinatario"></param>
        public Destinatario ActualizarUsuarioMasivamenteAD(Destinatario destinatario)
        {
            try
            {
                destinatario.ADNickName = _securityManager.GetADUserPrincipalName(destinatario.ADNickName);
                
                if (string.IsNullOrEmpty(destinatario.ADNickName))
                {
                    Lumini.BusinessLogic.Log.logManager.LogInfo("No se encontro al destinatario en AD");
                    return destinatario;
                }

                    Update(destinatario.ADNickName, destinatario.ADNickName.Split('@')[0].ToString());

                    Lumini.BusinessLogic.Log.logManager.LogInfo("Destinatario actualizado: " + destinatario.ADNickName);
                    return destinatario;
                }

            catch (Exception ex)
            {
                throw new Exception("<b>Error al actualizar el usuario:</b> " + destinatario.ADNickName + " <br/>" +
                                    "<b>Error:</b>  " + ex.Message);
            }
        }

        /// <summary>
        /// Convierte los caracteres especiales del destinatario 
        /// </summary>
        /// <param name="destinatario"></param>
        public static void ConvertirCaracteresEspecialesDestinatario(ref Destinatario destinatario)
        {
            destinatario.Nombre         = HelperString.EliminarCaracteresEspeciales(destinatario.Nombre);
            destinatario.Apellido       = HelperString.EliminarCaracteresEspecialesExceptoApostrofes(destinatario.Apellido);
            destinatario.SegundoNombre  = HelperString.EliminarCaracteresEspeciales(destinatario.SegundoNombre);
            destinatario.EMail          = HelperString.EliminarCaracteresEspeciales(destinatario.EMail);
            destinatario.ADNickName     = HelperString.EliminarCaracteresEspeciales(destinatario.ADNickName);
        }
        

    }
}
