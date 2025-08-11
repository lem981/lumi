using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;
using System.Net.Mail;
using System.Configuration;
using Lumini.BusinessLogic.Enumeraciones;


namespace Lumini.BusinessLogic
{
	
	public class NotificacionManager : BusinessLogicComponent
	{

        /// <summary>
        /// Envia Notificaciones Logs
        /// Logs
        /// </summary>
        public static void NotificarHelpDeskUsuarioAD(string message, Procesos process, Modulos modulo)
        {
            string body = HtmlString(message, process.ToString(), modulo.ToString(), LogType.Error.ToString());

            EnviarMail(ConfigurationSettings.AppSettings["fromMailLog"], ConfigurationSettings.AppSettings["toMailLog"], ConfigurationSettings.AppSettings["toMailSubject"], body);
        }

        /// <summary>
        /// Envia Notificaciones al no encontrar un archivo pdf,zip a los mails contenidos en la key
        /// Logs
        /// </summary>
        public static void NotificarArchivoNoEncontrado(Procesos process, Modulos modulo, string fileName, string idEnvio)
        {
            string msj = string.Format($"<article><h2>No se pudo generar el archivo en el envio de Lumini. Tener en cuenta que el mismo no se sincronizara con campus virtual</h2>Nombre de Archivo: {fileName}</br></br>Id Envio: {idEnvio}</article>");
            string body = HtmlString(msj, process.ToString(), modulo.ToString(), LogType.Notification.ToString());

            EnviarMail(ConfigurationSettings.AppSettings["fromMailLog"], ConfigurationSettings.AppSettings["MAIL_NOTIFICACION_ARCHIVO_NO_ENCONTRADO"], ConfigurationSettings.AppSettings["toMailNoEncontradoSubject"], body);
        }

        /// <summary>
        /// Envia mail 
        /// </summary>
        private static void EnviarMail(string from, string to, string subject, string body)
        {
            try
            {
                //si el boby es empty cancelo el envio de mail
                if (body.Equals(string.Empty))
                    return;

                MailMessage message = new MailMessage();
                message.IsBodyHtml = true;
                message.From = new MailAddress(from);

                foreach (var t in to.Split('|'))
                    message.To.Add(t);
              
                message.Subject = subject;
                message.Body = body;

                SmtpClient client = new SmtpClient();
                client.Timeout = 60000;
                client.Send(message);
            }
            catch (Exception ex)
            {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.EnviarMail);
            }
        }

         /// <summary>
        /// Armo el texto en formato html
        /// </summary>
        /// <param name="message"></param>
        /// <param name="process"></param>
        /// <param name="modulo"></param>
        /// <param name="tipo"></param>
        /// <returns></returns>
        static string HtmlString(string message, string process, string modulo,string tipo)
        {

            return string.Format("<table cellpadding=\"0\" cellspacing=\"0\" style=\"border: Solid 1px Black;\"><tr><td style=\"background-color:#c8ced3; width:30px;\">Tipo</td><td style=\"background-color:#c8ced3; width:80px;\">Fecha</td><td style=\"background-color:#c8ced3;width:300px;\">Modulo:</td><td style=\"background-color:#c8ced3;width:300px;\">Proceso</td><td style=\"background-color:#c8ced3;width:100%;\">Error</td></tr><tr><td style=\"border:Solid 1px Black;width:300px;\">{4}</td><td style=\"border:Solid 1px Black;width:300px;\">{0}</td><td style=\"border:Solid 1px Black;width:300px;\">{1}</td><td style=\"border:Solid 1px Black;width:300px;\">{2}</td><td style=\"border:Solid 1px Black;width:300px;\">{3}</td></tr></Table>", DateTime.Now.ToString(), modulo, process, message, tipo);
        }


        public enum LogType
        {
            Error,
            Warign,
            Notification
        }

        static string ReplaceNewlines(string blockOfText, string replaceWith)
        {
            return blockOfText.Replace("\r\n", replaceWith).Replace("\n", replaceWith).Replace("\r", replaceWith).Replace("<br/>", replaceWith);
        }
	}
}