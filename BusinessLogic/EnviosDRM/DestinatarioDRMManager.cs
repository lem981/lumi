using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.EnviosDRM;
using System.Data;
using Lumini.BusinessLogic.Security;
using Lumini.Common;
using System.Configuration;
using Lumini.BusinessLogic.Envios;
using Lumini.DataAccess.EnviosDRM;


namespace Lumini.BusinessLogic.EnviosDRM
{
    public class DestinatarioDRMManager
    {
        private DestinatarioDRMDataAccess _destinatarioDRMDataAccess = new DestinatarioDRMDataAccess();
        private UsuarioDRMManager _usuarioDRMManager = new UsuarioDRMManager();
        private UsuarioIAEPublishingManager _usuarioPublishingManager = new UsuarioIAEPublishingManager();

        //private string usuarioCalidad = ConfigurationSettings.AppSettings["USUARIO_CALIDAD"].ToString().ToLower();
        
        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRM GetByEMail(string email)
        {
            var d = this._destinatarioDRMDataAccess.GetByEMail(email);
            d.SetGuardado();
            return d;
        }

        public string GetPassword(string password)
        {
            if (!string.IsNullOrEmpty(password))
                return Common.Encryptation.Decrypt(password);
            else
                return password;
                
        }

        public string EncryptPassword(string password)
        {
            if (!string.IsNullOrEmpty(password))
                return Common.Encryptation.Encrypt(password);
            else
                return password;
        }


        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRM GetByUserAndEnvio(string userName, int idEnvio)
        {
            var d = this._destinatarioDRMDataAccess.GetByUserAndEnvio(userName, idEnvio);
            d.SetGuardado();
            return d;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRM Get(DestinatarioDRM destinatario)
        {
            var d = this._destinatarioDRMDataAccess.Get(destinatario);
            d.SetGuardado();
            return d;
        }

        /// <summary>
        /// Obtiene Destinatarios de Base de Datos y del CRM de un envío en particular. También marca como para "Eliminar" aquellos
        /// Destinatarios que están grabados en la base de datos pero no están viniendo desde el CRM.
        /// </summary>
        /// <param name="envio"></param>
        /// <returns></returns>
        public List<DestinatarioDRM> GetList(EnvioDRM envio)
        {
            List<DestinatarioDRM> destinatarios = this._destinatarioDRMDataAccess.GetList(envio);

            if (destinatarios == null)
                return null;

            destinatarios.ForEach(d => { d.Usuario = _usuarioDRMManager.GetById(d.IdUsuario); d.SetGuardado(); });
            destinatarios.ForEach(d => { d.UsuarioPublishing = _usuarioPublishingManager.Get(d.IdUsuarioPublishing); d.SetGuardado(); });

            destinatarios.ForEach(d =>
            {
                if (d.Usuario != null)
                    d.EmailVerificado = _usuarioDRMManager.VerificarMail(d.Usuario.Email);

                if (d.UsuarioPublishing != null)
                    d.EmailVerificado = _usuarioDRMManager.VerificarMail(d.UsuarioPublishing.UsuarioEmail);
            });

            return destinatarios;
        }

        /// <summary>
        /// Obtiene solo aquellos destinatarios que se encuentran en la BD de Lumini.
        /// </summary>
        /// <param name="envio"></param>
        /// <returns></returns>
        public List<DestinatarioDRM> GetListPersistidos(EnvioDRM envio)
        {
            var destinatarios = _destinatarioDRMDataAccess.GetList(envio);

            destinatarios.ForEach(d => { d.Usuario = _usuarioDRMManager.GetById(d.IdUsuario); d.SetGuardado(); });
            destinatarios.ForEach(d => { d.UsuarioPublishing = _usuarioPublishingManager.Get(d.IdUsuarioPublishing); d.SetGuardado(); });

            destinatarios.ForEach(d =>
            {
                if (d.Usuario != null)
                    d.EmailVerificado = _usuarioDRMManager.VerificarMail(d.Usuario.Email);

                if (d.UsuarioPublishing != null)
                    d.EmailVerificado = _usuarioDRMManager.VerificarMail(d.UsuarioPublishing.UsuarioEmail);
            });

            return destinatarios;
        }

        /// <summary>
        /// Verifica que los Destinatarios tengan cargadoslos siguientes datos:
        /// Mail
        /// Que no se encuentre repetido el Destinatario en el envío.
        /// </summary>
        /// <param name="destinatarios"></param>
        public void ValidarDestinatarios(List<DestinatarioDRM> destinatarios)
        {
            foreach (var destinatario in destinatarios)
            {
                if (destinatario.Usuario != null && destinatario.Usuario.UsuarioID != 0 &&  String.IsNullOrEmpty(destinatario.Usuario.Email))
                    throw new ArgumentNullException("El destinatario " + destinatario.Usuario.Nombre + " " + destinatario.Usuario.Apellido + " no tiene dirección de correo electrónico");
              
                if (destinatario.UsuarioPublishing != null && destinatario.UsuarioPublishing.Id != 0 && String.IsNullOrEmpty(destinatario.UsuarioPublishing.UsuarioEmail))
                    throw new ArgumentNullException("El destinatario " + destinatario.UsuarioPublishing.UsuarioNombre + " " + destinatario.UsuarioPublishing.UsuarioApellido + " no tiene dirección de correo electrónico");

            }
        }

        

        public void InsertOrUpdate(DestinatarioDRM destinatario)
        {
            if (destinatario.Guardado)
                //if (destinatario.Modified) // los destinatarios simpre se actualizan con los datos del CRM
                _destinatarioDRMDataAccess.Update(destinatario);
            else
            {
                int id = _destinatarioDRMDataAccess.Insert(destinatario);
                new ReflectionManager().setIdInAllElements(destinatario, "IdDestinatario", id);
            }

            destinatario.SetUnModified();
            destinatario.SetGuardado();
        }

        /// <summary>
        /// Elimina un objeto <see cref="DestinatarioPedido"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="DestinatarioPedido" /></param>
        public void Delete(DestinatarioDRM destinatario)
        {
            this._destinatarioDRMDataAccess.Delete(destinatario);
        }

        public void EnviarMails(EnvioDRM envio)
        {
            var destinatarios = envio.Destinatarios;
            var nm = new NotificacionDestinatarioDRMManager();

            foreach (var destinatario in destinatarios.FindAll(d => d.enviado == false && (d.Usuario != null && !String.IsNullOrEmpty(d.Usuario.Email) || d.UsuarioPublishing != null && !String.IsNullOrEmpty(d.UsuarioPublishing.UsuarioEmail)) && d.Activo && d.EmailVerificado))
            {
                NotificarDestinatarioDRM notificacion = nm.GetNotificacion(destinatario);
                if (notificacion == null)
                    nm.Insert(destinatario);
                else
                {
                    if (destinatario.Usuario != null && destinatario.Usuario.UsuarioID > 0)
                        nm.Update(notificacion.Id, false, destinatario.Usuario.Email, DateTime.Now, null);
                  
                    if (destinatario.UsuarioPublishing != null && destinatario.UsuarioPublishing.Id > 0)
                        nm.Update(notificacion.Id, false, destinatario.UsuarioPublishing.UsuarioEmail, DateTime.Now, null);
                }
            }
        }

        /// <summary>
        /// Retorna Verdadero cuando el Destinatario tuvo credenciales enviadas para algún Envio sin especificar cual
        /// </summary>
        /// <param name="destinatario"></param>
        /// <returns></returns>
        private bool CredencialesEnviadas(string adNickName)
        {
            if (!String.IsNullOrEmpty(adNickName))
            {
                var dest = _destinatarioDRMDataAccess.CredencialesEnviadas(adNickName);
                return dest != null;
            }
            return false;
        }


        public void ValidarMails(List<DestinatarioDRM> destinatarios)
        {
            foreach (var d in destinatarios)
                d.EmailVerificado = _usuarioDRMManager.VerificarMail(d.Usuario.Email);
        }

        /// <summary>
        /// Valida que el mail del Destinatario tenga una Estructura de E-Mail válida.
        /// </summary>
        /// <param name="destinatario"></param>
        public void ValidarMail(DestinatarioDRM destinatario)
        {
            destinatario.EmailVerificado = _usuarioDRMManager.VerificarMail(destinatario.Usuario.Email);
        }



        /// <summary>
        /// Dada una lista de destinarios, filtra los que estan marcados como "EnEliminacion", eliminandolos.
        /// </summary>
        /// <param name="destinatarios">Lista de destinarios a filtrar.</param>
        /// <returns>Lista de destinatarios filtrada.</returns>
        public List<DestinatarioDRM> FiltrarDestinatariosEliminados(IList<DestinatarioDRM> destinatarios)
        {
            var destFiltrados = new List<DestinatarioDRM>();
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
        public void UpdateEnviado(DestinatarioDRM destinatario)
        {
            _destinatarioDRMDataAccess.UpdateEnviado(destinatario);
            destinatario.SetUnModified();
            destinatario.SetGuardado();
        }
    }
}
