using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class NotificacionDestinatarioManager
    {
        private NotificarDestinatarioDataAccess _destinatarioDataAccess = new NotificarDestinatarioDataAccess();

        /// Retorna las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesDestinatario(string usuarioCalidad)
        {
            return _destinatarioDataAccess.GetNotificacionesPendientes(usuarioCalidad).Tables[0];
        }

        /// <param name="destinatario"></param>
        public NotificarDestinatario GetNotificacion(Destinatario destinatario)
        {
            return _destinatarioDataAccess.Get(destinatario);
        }

        /// Retorna las notificaciones por Materias pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesDestinatarioxMateria(string usuarioCalidad)
        {
            return _destinatarioDataAccess.GetNotificarUsuarioXMaterias(usuarioCalidad).Tables[0];
        }

        /// <summary>
        /// Actualiza el estado de la notificación 
        /// seteandola como enviada
        /// </summary>
        /// <param name="id"></param>
        /// <param name="enviado"></param>
        /// <param name="email"></param>
        /// <param name="fechaAlta"></param>
        /// <param name="fechaEnvio"></param>
        public void Update(int id, bool enviado, string email, DateTime? fechaAlta, DateTime? fechaEnvio)
        {
            _destinatarioDataAccess.Update(id, enviado, email, fechaAlta, fechaEnvio);
        }

        /// <param name="idNotificacion"></param>
        public void Delete(int idNotificacion)
        {
            _destinatarioDataAccess.Delete(idNotificacion);
        }

        /// <summary>
        /// Persiste la notificación para el usuario
        /// esto pone la notificación en cola.
        /// </summary>
        /// <param name="destinatario"></param>
        public void Insert(Destinatario destinatario)
        {
            _destinatarioDataAccess.Insert(destinatario);
        }

        /// <param name="idDestinatario"></param>
        /// <param name="IdEnvio"></param>
        /// <param name="enviado"></param>
        public void ActualizarDestinatarioEnviado(int idDestinatario, int IdEnvio,bool enviado)
        {
            _destinatarioDataAccess.ActualizarDestinatarioEnviado(idDestinatario, IdEnvio, enviado);
        }
    }
}
