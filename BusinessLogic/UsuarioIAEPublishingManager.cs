using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Logica de negocio para la entidad UsuarioIAEPublishing
    /// </summary>
    public class UsuarioIAEPublishingManager : BusinessLogicComponent
    {
        private UsuarioIAEPublishingDataAccess _usuarioIAEPublishingDataAccess = new UsuarioIAEPublishingDataAccess();

        public enum TipoUsuario
        {
            Profesor    = 4,
            Particular  = 1,
            Institucion = 3,
            Miembro     = 7,
            Austral     = 10,
            Antiguo     = 5,
            OrganizacionNoAcademica     = 2
        }


        /// <summary>
        /// Retorna un objeto <see cref="UsuarioIAEPublishing"/>, segun su primary key.
        /// </summary>
        /// <param name="usuarioID">El atributo UsuarioId del objeto <see cref="UsuarioIAEPublishing" /></param>
        /// <returns>Un objeto <see cref="UsuarioIAEPublishing"/>.</returns>
        public UsuarioIAEPublishing Get(int usuarioID)
        {
            return this._usuarioIAEPublishingDataAccess.Get(usuarioID); ;
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as UsuarioIAEPublishing.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<UsuarioIAEPublishing> List()
        {
            return this._usuarioIAEPublishingDataAccess.List();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as UsuarioIAEPublishing.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<UsuarioIAEPublishing> GetList()
        {
            return this._usuarioIAEPublishingDataAccess.GetList();
        }

        /// <summary>
        /// Retorna los usuario para la grilla de usuarios
        /// </summary>
        /// <returns></returns>
        public DataSet GetUsuarioDs(string nombre, string apellido, string email, int isActivo, int isBloquedo, int isAprobado, int isPagoDiferido, int idTipoUsuario)
        {
            return (new UsuarioIAEPublishingDataAccess()).GetUsuariosDs(nombre, apellido, email, isActivo, isBloquedo, isAprobado, isPagoDiferido, idTipoUsuario);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as UsuarioIAEPublishing.
        /// insertando en la coleccion el objeto pasado por parametro
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<UsuarioIAEPublishing> GetList(string value, string text)
        {
            return this._usuarioIAEPublishingDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as UsuarioIAEPublishing.
        /// insertando en la coleccion el objeto que represeanta el item todos seleccionados
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<UsuarioIAEPublishing> GetListWithAllItem()
        {
            return this._usuarioIAEPublishingDataAccess.GetList("-1", "<Todos>");
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as UsuarioIAEPublishing.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<UsuarioIAEPublishing> GetList(string valueMember, string displayMember, string value, string text)
        {
            _usuarioIAEPublishingDataAccess.displayMember = displayMember;
            _usuarioIAEPublishingDataAccess.valueMember = valueMember;
            return this._usuarioIAEPublishingDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as UsuarioIAEPublishing.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            return this._usuarioIAEPublishingDataAccess.GetDataSet();
        }

        /// <summary>
        /// Inserta un objeto <see cref="UsuarioIAEPublishing"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="usuarioIAEPublishing">El objeto <see cref="UsuarioIAEPublishing"/> a insertar.</param>
        public void Insert(UsuarioIAEPublishing usuarioIAEPublishing)
        {
            this._usuarioIAEPublishingDataAccess.Insert(usuarioIAEPublishing);
            (new NotificarUsuarioPublishingManager()).AddNotificacionUsuario(usuarioIAEPublishing.Id);
            HistoriaUsuario _hu = new HistoriaUsuario();
            _hu.UsuarioId = usuarioIAEPublishing.Id;
            _hu.FechaCreacion = DateTime.Now;
            _hu.Password = usuarioIAEPublishing.UsuarioPassword;
            (new HistoriaUsuarioManager()).Insert(_hu);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="UsuarioIAEPublishing"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="usuarioIAEPublishing">El objeto <see cref="UsuarioIAEPublishing"/> a actualizar.</param>
        public void Update(UsuarioIAEPublishing usuarioIAEPublishing)
        {
            int rowsAffected = this._usuarioIAEPublishingDataAccess.Update(usuarioIAEPublishing);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Elimina un objeto <see cref="UsuarioIAEPublishing"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="usuarioID">El atributo UsuarioId del objeto <see cref="UsuarioIAEPublishing" /></param>
        public void Delete(int usuarioID)
        {
            int rowsAffected = this._usuarioIAEPublishingDataAccess.Delete(usuarioID);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Valido el loggin para el portal de publishing
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        public void PublishingLoggin(object user, object password)
        {                             
            UsuarioIAEPublishing _oUser = GetByUsuarioLoggin(user.ToString());
            if (_oUser != null)
            {
                if (isUsuarioSiebel(_oUser.IdTipoDocumento))
                    logginSiebel(_oUser);
                else
                    (new UsuarioIAEPublishingDataAccess()).ValidarLogin(user.ToString(), password.ToString());
            }
            else
            {
                (new UsuarioIAEPublishingDataAccess()).ValidarLogin(user.ToString(), password.ToString());
            }
        }

        /// <summary>
        /// Actualiza la password para el usuario seleccionado
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="nuevaPassword"></param>
        public void PasswordUpdate(UsuarioIAEPublishing usuario, string nuevaPassword)
        {
            (new UsuarioIAEPublishingDataAccess()).PasswordUpdate(usuario.UsuarioLogin, usuario.UsuarioPassword, nuevaPassword);
        }

        /// <summary>
        /// Retorno el usuario según el nombre loggin
        /// </summary>
        /// <param name="usuarioLoggin"></param>
        /// <returns></returns>
        public UsuarioIAEPublishing GetByUsuarioLoggin(string usuarioLoggin)
        {
            return (new UsuarioIAEPublishingDataAccess()).GetByLoggin(usuarioLoggin);
        }

        /// <summary>
        /// Retorna la tablas para llenar los filtros de UsuarioIAEPublishing
        /// </summary>
        /// <returns></returns>
        public DataSet GetFiltrosIntellisense()
        {
            return (new UsuarioIAEPublishingDataAccess()).GetUsuarioIntellisense();
        }

        /// <summary>
        /// Envia el mail al usuario para con las password actual
        /// </summary>
        /// <param name="mailto"></param>
        public void RecuperarPassword(string mailto)
        {
            var _resutl = from u in (new UsuarioIAEPublishingManager()).GetList()
                          where u.UsuarioEmail == mailto
                          select u;
            if (_resutl.Count() == 0)
            {
                Exception _ex = new Exception("El mail no se encuentra registrado");
                _ex.Source = "Lumini";
                throw _ex;
            }

            Notificaciones _notificar = new Notificaciones();
            _notificar.FechaAlta = DateTime.Now;
            _notificar.Email_Recupero_Password = mailto;
            (new NotificacionesManager()).Insert(_notificar);
        }

        /// <summary>
        /// Retorna si el usuario del drm es excentoDoNotCopy
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        public bool isUsuarioExcentoDoNotCopyByDRM(Guid idDRM)
        {
            return (new UsuarioIAEPublishingDataAccess()).IsUsuarioExcentoDoNotCopy(idDRM);
        }

        /// <summary>
        /// Retorno el usuario para el filtro de autocompletar
        /// </summary>
        /// <param name="usuarios"></param>
        /// <param name="valor"></param>
        /// <returns></returns>
        public UsuarioIAEPublishing GetSearchAutoCompletar(List<UsuarioIAEPublishing> usuarios, string valor)
        {
            var _result = from U in usuarios
                          where string.Format("{0}, {1} {2}", U.UsuarioApellido, U.UsuarioNombre, U.UsuarioSegundoNombre).Replace(" ", string.Empty).Equals(valor.Replace(" ", string.Empty).Replace("\t", string.Empty))
                          select U;

            if (_result.Count() > 0)
                return _result.ElementAt(0);

            return null;
        }

        /// <summary>
        /// Retorna el usuarioIAEPublishing según los datos del contactSiebel
        /// correspondiente al número de documento
        /// EJEMPLO DEL VALOR NRODOCUMENTO: FORMATO(nn.nnn.nnn)
        /// </summary>
        /// <param name="nroDocumento"></param>
        /// <param name="idTipoDocumento"></param>
        /// <returns></returns>
        public UsuarioIAEPublishing GetAntiguoByNroDocumento(object nroDocumento, int idTipoDocumento)
        {
            UsuarioIAEPublishing _oUsuario = (new UsuarioIAEPublishingDataAccess()).GetAntiguoByNroDocumento(nroDocumento, idTipoDocumento);
            _oUsuario.UsuarioLogin = (new Security.SecurityManager()).GetUserLogonByDocumento(idTipoDocumento, nroDocumento.ToString());
            _oUsuario.UsuarioUsuarioNT = _oUsuario.UsuarioLogin;
            return _oUsuario;
        }

        /// <summary>
        /// Retorna si el usuario pertenece a siebel
        /// </summary>
        /// <param name="idTipoDocumento"></param>
        /// <returns></returns>
        private bool isUsuarioSiebel(int idTipoDocumento)
        {
            int _idAntiguo = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["ANTIGUO"]);
            int _idMiembro = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["MIEMBRO"]);

            if (idTipoDocumento.Equals(_idAntiguo) || idTipoDocumento.Equals(_idMiembro))
                return true;

            return false;
        }

        /// <summary>
        /// Valida si el usuario tiene permiso de loggin
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private void logginSiebel(UsuarioIAEPublishing user)
        {
            if (!user.UsuarioActivo || user.UsuarioBloqueado)
            {
                Exception ex = new Exception("Acceso no permitido");
                ex.Source="Lumini";
                throw ex;
            }

            UsuarioIAEPublishing _ouser = GetAntiguoByNroDocumento(user.NumeroDocumento, user.IdTipoDocumento);
            user.IdTipoUsuario = _ouser.IdTipoUsuario;
            user.UsuarioNombre = _ouser.UsuarioNombre;
            user.UsuarioSegundoNombre = _ouser.UsuarioSegundoNombre;
            user.UsuarioApellido = _ouser.UsuarioApellido;
            Update(user);
        }

        
        public bool Login(string username, string password)
        {
            try
            {
                PublishingLoggin(username, password);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public bool Login(string username)
        {
            UsuarioIAEPublishing _oUser = GetByUsuarioLoggin(username.ToString());
            if (_oUser != null)
                return true;

            return false;
        }
    }
}