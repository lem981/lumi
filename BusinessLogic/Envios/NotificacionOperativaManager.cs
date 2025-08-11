using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Security;
using System.IO;
using Lumini.DataAccess.Envios;
using System.DirectoryServices;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Xml;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{
    public class NotificacionOperativaWrapper
    {
        public int IdEnvio { get; set; }
        public string BodyMail { get; set; }
        public string AsuntoMail { get; set; }
        public StringBuilder SbMain { get; set; }
        public StringBuilder SbNoExisteAD { get; set; }
        public StringBuilder SbPasswordInvalida { get; set; }
        public StringBuilder SbMailInvalido { get; set; }
        public string MailTo { get; set; }
        public List<int> ListaIDs { get; set; }
    }

    public class NotificacionOperativaManager
    {
        private NotificacionOperativaDataAccess _notificacionOperativaDataAccess = new NotificacionOperativaDataAccess();
        private string XML_Header_Notificacion_operativa = ConfigurationSettings.AppSettings["XML_Header_Notificacion_operativa"];
        private string XML_TableStyle_Notificacion_operativa = ConfigurationSettings.AppSettings["XML_TableStyle_Notificacion_operativa"];
        private string NOTIFICACION_OPERATIVA_INTERVALO = ConfigurationSettings.AppSettings["NOTIFICACION_OPERATIVA_INTERVALO"];
        private string NOTIFICACION_OPERATIVA_RANGO_HORARIO = ConfigurationSettings.AppSettings["NOTIFICACION_OPERATIVA_RANGO_HORARIO"];
        private string NOTIFICACION_OPERATIVA_DIAS_EXCLUIDOS = ConfigurationSettings.AppSettings["NOTIFICACION_OPERATIVA_DIAS_EXCLUIDOS"];
        
        
        public string URL_Lumini_Consulta_Envio = ConfigurationSettings.AppSettings["URL_LUMINI_CONSULTA_ENVIO"];
        public string DestinatarioNotificacion { get { return ConfigurationSettings.AppSettings["Destinatario_Notificacion_Operativa"]; } }
        public string DESTINATARIO_MAIL_BACKOFFICE { get { return ConfigurationSettings.AppSettings["DESTINATARIO_MAIL_BACKOFFICE"]; } }
        public string INTERVALO_MAIL_BACKOFFICE = ConfigurationSettings.AppSettings["INTERVALO_MAIL_BACKOFFICE"];


        /// Retorna las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetPendientes()
        {
            return _notificacionOperativaDataAccess.GetPendientes().Tables[0];
        }

        public NotificacionOperativa Get(int id)
        {
            return _notificacionOperativaDataAccess.Get(id);
        }


        /// <summary>
        /// Obtiene una Notificación Operativa por Id de Destinatario
        /// </summary>
        /// <param name="destinatario"></param>
        /// <returns></returns>
        public NotificacionOperativa GetPorDestinatario(Destinatario destinatario)
        {
            return _notificacionOperativaDataAccess.ObetenerPorDestinatario(destinatario);
        }


        /// <summary>
        /// Este método retorna verdadero cuando una Notificación Operativa tiene que ser Insertada o Actualizada en la base de datos
        /// </summary>
        /// <param name="fechaUltimaNotificacion"></param>
        /// <returns></returns>
        public bool DebeNotificar(DateTime? fechaUltimaNotificacion)
        {
            bool retorno = false;
            string[] dias_excluidos = NOTIFICACION_OPERATIVA_DIAS_EXCLUIDOS.Split('|');
            string[] rangoHoras = NOTIFICACION_OPERATIVA_RANGO_HORARIO.Split('|');
            int intervaloMinutos = System.Convert.ToInt32(NOTIFICACION_OPERATIVA_INTERVALO);

            //Lista que guarda los días de la semana en los cuales no se debe notificar nada
            List<DayOfWeek> diasExcluidos = new List<DayOfWeek>();
            foreach (string diaExcluido in dias_excluidos)
            {
                DayOfWeek dia = (DayOfWeek)DayOfWeek.Parse(typeof(DayOfWeek), diaExcluido);
                diasExcluidos.Add(dia);
            }

            //Si la fechaUltimaNotificacion es NULL se comprueba que se esté dentro de los días habilitados para enviar la notificación
            //y ademas que la hora actual esté ubicada dentro del rango de horas permitido para enviar notificaciones. Se hizo esto
            //para que no se generen mails a Help-Desk en un horario que no hay nadie trabajando que pueda solucionar los problemas
            //detectados con los Destinatarios.
            if (fechaUltimaNotificacion == null)
            {
                if (!diasExcluidos.Any(d => DateTime.Now.DayOfWeek == d)
                    && DateTime.Now.Hour >= System.Convert.ToInt32(rangoHoras[0])
                    && DateTime.Now.Hour <= System.Convert.ToInt32(rangoHoras[1]))
                    retorno = true;
            }
            else
            {
                //Si la fechaUltimaNotificacion tiene un valor, se virifica que hayan pasado las horas establecidad para volver
                //a enviar otra notificación. Ademas de esto, se comprueban también todos los puntos citados en el comentario anterior.
                if (!diasExcluidos.Any(d => DateTime.Now.DayOfWeek == d)
                    && DateTime.Now.Hour >= System.Convert.ToInt32(rangoHoras[0])
                    && DateTime.Now.Hour <= System.Convert.ToInt32(rangoHoras[1])
                    && fechaUltimaNotificacion.Value <= DateTime.Now.AddMinutes(intervaloMinutos * -1))
                    retorno = true;
            }

            return retorno;
        }


        /// <summary>
        /// Genera un nueva Notificación Operativa  en Base de Datos si se cumplen las condiciones para ingresarla o para Actualizar
        /// una existente.
        /// </summary>
        /// <param name="destinatario"></param>
        /// <param name="envio"></param>
        /// <param name="existeAD"></param>
        /// <param name="passowordValida"></param>
        /// <param name="mailValido"></param>
        /// <param name="destinatariosValidos"></param>
        public void Notificar(Destinatario destinatario, Envio envio, bool existeAD, bool passowordValida, bool mailValido, bool destinatariosValidos)
        {
            var notificacionOperativa = this.GetPorDestinatario(destinatario);

            if(notificacionOperativa == null)
            {
                notificacionOperativa = new NotificacionOperativa()
                {
                    IdEnvio = destinatario.IdEnvio,
                    IdDestinatario = destinatario.IdDestinatario,
                    FechaAlta = DateTime.Now,
                    FechaUltimaNotificacion = null,
                    BodyMail = null,
                    ExisteAD = existeAD,
                    PasswordValida = passowordValida,
                    MailValido = mailValido,
                    DestinatariosValidos = destinatariosValidos
                };

                this.Insert(notificacionOperativa);
            }
            else
            {
                notificacionOperativa.Activa = true;
                notificacionOperativa.FechaAlta = DateTime.Now;
                notificacionOperativa.ExisteAD = existeAD;
                notificacionOperativa.PasswordValida = passowordValida;
                notificacionOperativa.MailValido = mailValido;
                notificacionOperativa.DestinatariosValidos = destinatariosValidos;
                this.Update(notificacionOperativa);
            }
        }

        public void Insert(NotificacionOperativa notificacionOperativa)
        {
            _notificacionOperativaDataAccess.Insert(notificacionOperativa);
        }

        public void Update(NotificacionOperativa notificacionOperativa)
        {
            _notificacionOperativaDataAccess.Update(notificacionOperativa);
        }

        public void Delete(NotificacionOperativa notificacionOperativa)
        {
            _notificacionOperativaDataAccess.Delete(notificacionOperativa);
        }


        public void ActualizarEnvioNotificacion(int id, string bodyMail)
        {
            _notificacionOperativaDataAccess.ActualizarEnvioNotificacion(id, bodyMail);
        }

        public string GetHead(string tag)
        {
            XmlNodeList head = getXML().GetElementsByTagName(tag);
            return head[0].InnerText;
        }

        public string GetFooter()
        {
            XmlNodeList footer = getXML().GetElementsByTagName("footer");
            return footer[0].InnerText;
        }

        public string GetBody(string tag)
        {
            XmlNodeList body = getXML().GetElementsByTagName(tag);
            return body[0].InnerText;
        }

        private XmlDocument getXML()
        {
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(XML_Header_Notificacion_operativa);

            return xDoc;
        }

        public string GetTableHeader()
        {
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(XML_TableStyle_Notificacion_operativa);

            XmlNodeList header = xDoc.GetElementsByTagName("header");
            return header[0].InnerText;
        }

        public string GetTableRow()
        {
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(XML_TableStyle_Notificacion_operativa);

            XmlNodeList row = xDoc.GetElementsByTagName("row");
            return row[0].InnerText;
        }
    }
}
