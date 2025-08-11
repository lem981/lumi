using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.DataAccess.EnviosDRM;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class NotificacionDestinatarioDRMManager
    {
        private NotificarDestinatarioDRMDataAccess _destinatarioDataAccess = new NotificarDestinatarioDRMDataAccess();

        /// Retorna las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesDestinatario()
        {
            return _destinatarioDataAccess.GetNotificacionesPendientes().Tables[0];
        }

        public NotificarDestinatarioDRM GetNotificacion(DestinatarioDRM destinatario)
        {
            return _destinatarioDataAccess.Get(destinatario);
        }

        /// Retorna las notificaciones por Materias pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesDestinatarioxMateria()
        {
            return _destinatarioDataAccess.GetNotificarUsuarioXMaterias().Tables[0];
        }



        /// <summary>
        /// Actualiza el estado de la notificación 
        /// seteandola como enviada
        /// </summary>
        /// <param name="idNotificacion"></param>
        public void Update(int id, bool enviado, string email, DateTime? fechaAlta, DateTime? fechaEnvio)
        {
            _destinatarioDataAccess.Update(id, enviado, email, fechaAlta, fechaEnvio);
        }

        /// <summary>
        /// Persiste la notificación para el usuario
        /// esto pone la notificación en cola.
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void Insert(DestinatarioDRM destinatario)
        {
            _destinatarioDataAccess.Insert(destinatario);
        }

        public void ActualizarDestinatarioEnviado(int idDestinatario, int IdEnvio,bool enviado)
        {
            _destinatarioDataAccess.ActualizarDestinatarioEnviado(idDestinatario, enviado);
        }
    }
}
