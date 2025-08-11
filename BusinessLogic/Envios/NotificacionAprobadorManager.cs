using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class NotificacionAprobadorManager
    {
        /// <summary>
        /// Retorna las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesAprobador()
        {
            return (new NotificarAprobadorDataAccess()).GetNotificarUsuario().Tables[0];
        }

        /// <summary>
        /// Actualiza el estado de la notificación 
        /// seteandola como enviada
        /// </summary>
        /// <param name="idNotificacion"></param>
        public void ActualizarEnvioNotificacion(int id)
        {
            (new NotificarAprobadorDataAccess()).ActualizarEnvioNotificacion(id);
        }

        /// <summary>
        /// Persiste la notificación para el usuario
        /// esto pone la notificación en cola.
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void AddNotificacionUsuario(Aprobador aprobador, int idEnvio)
        {
            (new NotificarAprobadorDataAccess()).AddNotificarUsuario(aprobador, idEnvio);
        }
    }
}
