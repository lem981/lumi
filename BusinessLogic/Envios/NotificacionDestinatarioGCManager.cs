using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class NotificacionDestinatarioGCManager
    {
        /// Retorna las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesDestinatario()
        {
            return (new NotificarDestinatarioGCDataAccess()).GetNotificarUsuario().Tables[0];
        }

        /// <summary>
        /// Actualiza el estado de la notificación 
        /// seteandola como enviada
        /// </summary>
        /// <param name="idNotificacion"></param>
        public void ActualizarEnvioNotificacion(int id)
        {
            (new NotificarDestinatarioGCDataAccess()).ActualizarEnvioNotificacion(id);
        }

        /// <summary>
        /// Persiste la notificación para el usuario
        /// esto pone la notificación en cola.
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void AddNotificacionUsuario(Destinatario destinatario, int idEnvio,string body)
        {
            (new NotificarDestinatarioGCDataAccess()).AddNotificarUsuario(destinatario, idEnvio,body);
        }
    }
}
