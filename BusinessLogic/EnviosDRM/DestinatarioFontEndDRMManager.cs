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
using System.Net.Mail;


namespace Lumini.BusinessLogic.EnviosDRM
{
    public class DestinatarioFrontEndDRMManager
    {
        private DestinatarioFrontEndDRMDataAccess _destinatarioDRMDataAccess    = new DestinatarioFrontEndDRMDataAccess();
        private UsuarioFrontEndDRMManager _usuarioDRMManager                    = new UsuarioFrontEndDRMManager();
        private UsuarioIAEPublishingManager _usuarioPManager                    = new UsuarioIAEPublishingManager();

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su campo UserName.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRMFrontEnd GetByUserName(string userName)
        {
            return this._destinatarioDRMDataAccess.GetByUserName(userName);
        }

        /// <summary>
        /// Retorna un objeto <see cref="Destinatario"/>, segun su campo UserName.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Destinatario" /></param>
        /// <returns>Un objeto <see cref="Destinatario"/>.</returns>
        public DestinatarioDRMFrontEnd GetByMail(string mail)
        {
            return this._destinatarioDRMDataAccess.GetByMail(mail);
        }


        public bool SendMailRecoveryPassword(string mail)
        {
            try
            {
                UsuarioFrontEndDRMManager _usuarioDRMManager    = new UsuarioFrontEndDRMManager();
                MailManager mm                                  = new MailManager();

                var usuario = _usuarioDRMManager.GetByMail(mail);
                if (usuario == null)
                    return false;

                string _asunto  = String.Empty;
                string _body    = String.Empty;
                string _logo    = String.Empty;

                _asunto = mm.GetHeadRecoveryPasswordDRM();

                _body   = mm.GetBodyRecoveryPasswordDRM();
                _body   = _body.Replace("|Password|", Encryptation.Decrypt(usuario.Password));
                _body   = _body.Replace("|Usuario|", usuario.UserName);
                _logo   = System.Configuration.ConfigurationSettings.AppSettings["URL_IMAGEN_MAIL"];


                SendMail(usuario.Email, _asunto, _body, _logo);

                return true;

            }
            catch (Exception exception)
            {
                return false;
            }
        }


        public bool ExisteDestinatario(string userName)
        {
            return this._destinatarioDRMDataAccess.GetByUserName(userName) != null ? true : false;
        }

        public void SendMail(string to, string Asunto, string body)
        {
            SendMail(to, Asunto, body, null);
        }

        public void SendMail(string to, string Asunto, string body, string _logo)
        {
            MailMessage _mail = new MailMessage();
            _mail.IsBodyHtml = true;

            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");

            //Add Image

            if (!String.IsNullOrEmpty(_logo))
            {
                LinkedResource theEmailImage = new LinkedResource(_logo);
                theEmailImage.ContentId = "myImageID";
                htmlView.LinkedResources.Add(theEmailImage);
            }

            //Add view to the Email Message
            _mail.AlternateViews.Add(htmlView);


             _mail.To.Add(to);
             _mail.From = new MailAddress(System.Configuration.ConfigurationSettings.AppSettings["MAIL_FROM_DRM"], System.Configuration.ConfigurationSettings.AppSettings["MAIL_FROM_DRM_DISPLAY_NAME"]);
            _mail.Subject   = Asunto;
            _mail.Body      = body;

            SmtpClient _smtp = new SmtpClient();

            _smtp.Send(_mail);

        }


        public List<DestinatarioDRMFrontEnd> GetListPersistidos(EnvioDRMFrontEnd envio)
        {
            var destinatarios = _destinatarioDRMDataAccess.GetList(envio);

            destinatarios.ForEach(d => { d.Usuario = _usuarioDRMManager.GetById(d.IdUsuario); });
            destinatarios.ForEach(d => { d.UsuarioPublishing = _usuarioPManager.Get(d.IdUsuarioPublishing); });
            return destinatarios;
        }


    }
}