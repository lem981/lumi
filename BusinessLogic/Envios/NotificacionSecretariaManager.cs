using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;
using System.Net.Mail;
using System.Net;

namespace Lumini.BusinessLogic.Envios
{
    public class NotificacionSecretariaManager
    {
        /// Retorna las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesSecretaria()
        {
            return (new NotificarSecretariaDataAccess()).GetNotificarUsuario().Tables[0];
        }

        /// <summary>
        /// Actualiza el estado de la notificación 
        /// seteandola como enviada
        /// </summary>
        /// <param name="idNotificacion"></param>
        public void ActualizarEnvioNotificacion(int id)
        {
            (new NotificarSecretariaDataAccess()).ActualizarEnvioNotificacion(id);
        }

        /// <summary>
        /// Persiste la notificación para el usuario
        /// esto pone la notificación en cola.
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void AddNotificacionUsuario(Secretaria secretaria, int idEnvio, string comentario)
        {
            if (comentario == null)
                comentario = String.Empty;

            (new NotificarSecretariaDataAccess()).AddNotificarUsuario(secretaria, idEnvio, comentario);
        }

        public void SendMail(List<string> contactos, string Asunto, string body)
        {
            MailMessage _mail = new MailMessage();
            _mail.IsBodyHtml = true;

            foreach (string _str in contactos)
                _mail.To.Add(_str);
            _mail.From = new MailAddress(System.Configuration.ConfigurationSettings.AppSettings["MAIL_FROM"], System.Configuration.ConfigurationSettings.AppSettings["MAIL_FROM_DISPLAY_NAME"]);
            _mail.Subject = Asunto;
            _mail.Body = body;
            
             SmtpClient _smtp = new SmtpClient();
            
            _smtp.Send(_mail);

        }

       
    }
}
