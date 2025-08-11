using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Notificaciones Manager
    /// </summary>
    public class NotificacionesManager
    {

        /// <summary>
        /// Retorna la entidad de notificaciones
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Notificaciones Get(int id)
        {
            return (new NotificacionesDataAccess()).Get(id);
        }

        /// <summary>
        /// Retorna los usuarios cpgd pendientes de notificaciones
        /// </summary>
        /// <returns></returns>
        public DataSet GetUsuarioCPGDNotificaciones()
        {
            return (new NotificacionesDataAccess()).GetUsuarioCPGDNotificaciones();
        }

        /// <summary>
        /// Retorna las notificaciones correspondientes a los drm Manual o automáticos
        /// </summary>
        /// <param name="isManual"></param>
        /// <returns></returns>
        public DataSet GetNotificacionesEnvio(bool isManual, string usuario, string fecha, string titulo)
        {
            return (new NotificacionesDataAccess()).GetNotificacionesEnvio(isManual,usuario,fecha,titulo);
        }  

        /// <summary>
        /// Retona las notificaciones pendiente de envio para el usuario
        /// </summary>
        /// <param name="idUserCPGD"></param>
        /// <returns></returns>
        public DataSet GetNotificacionesByUserCPGD(int idUserCPGD)
        {
            return (new NotificacionesDataAccess()).GetNotificacionesByUserCPGD(idUserCPGD);
        }

        /// <summary>
        /// Retona la lista de OPN que han sido generados para el usuario indicado
        /// </summary>
        /// <param name="idUserCPGD"></param>
        /// <returns></returns>
        public DataSet GetLitsaOPNUserCPGD(int idUserCPGD)
        {
            return (new NotificacionesDataAccess()).GetListaOPNByUserCPGD(idUserCPGD);
        }


        /// <summary>
        /// Retorna la lista de notificaciones
        /// </summary>
        /// <returns></returns>
        public List<Notificaciones> GetList()
        {
            return (new NotificacionesDataAccess()).GetList();
        }        

        /// <summary>
        /// Persisto la notificación
        /// </summary>
        /// <param name="nObject"></param>
        public void Insert(Notificaciones nObject)
        {
            (new NotificacionesDataAccess()).Insert(nObject);
        }

        /// <summary>
        /// Retorna todas las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public List<Notificaciones> GetRecuperacionPassword()
        {
            return (new NotificacionesDataAccess()).GetRecuperacionPassword();
        }

        /// <summary>
        /// Actualizo el estado en la db
        /// </summary>
        /// <param name="nObject"></param>
        public void Update(Notificaciones nObject)
        {
            (new NotificacionesDataAccess()).Update(nObject);
        }

        /// <summary>
        /// Actualizo el estado en la db
        /// </summary>
        /// <param name="nObject"></param>
        /// <param name="enviado"></param>
        public void Update(Notificaciones nObject, bool enviado)
        {
            (new NotificacionesDataAccess()).Update(nObject,enviado);
        }

        /// <summary>
        /// Marca los la notificación para actualizar los OPN
        /// </summary>
        /// <param name="idMaterial"></param>
        public void NotificarActualizacionOPN(int idMaterial)
        {
            (new NotificacionesDataAccess()).NotificarActualizacionOPN(idMaterial);
        }

        /// <summary>
        /// Actualizo el estado de la notificación para la generación de OPN
        /// </summary>
        /// <param name="idDRM"></param>
        public void ActualizarEstadoOPN(Guid idDRM)
        {
            (new NotificacionesDataAccess()).ActualizarEstadoGeneracionOPN(idDRM);
        }

        /// <summary>
        /// Retorna el datatable con los id de drm que requieren 
        /// actualizar OPN
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesUpdateOPN()
        {
            return (new NotificacionesDataAccess()).GetNotificacionesUpdateOPN().Tables[0];
        }


        public void addNotificacionWorkflow(int idMaterial, DateTime fechaNotificacion, string tipoNotificacion, string estado, int enviado)
        {

            NotificacionesWorkflow nw = new NotificacionesWorkflow();
            nw.enviado = enviado;
            nw.estado = estado;
            nw.idmaterial = idMaterial;
            nw.fechaNotificacion = fechaNotificacion;
            nw.tipoNotificacion = tipoNotificacion;

            new NotificacionesDataAccess().InsertNW(nw);

        }

    }

    /// <summary>
    /// Administra la notificación de usuario 
    /// pendientes de aprobación por publishing
    /// </summary>
    public class NotificarUsuarioPublishingManager
    {
        /// <summary>
        /// Retorna las notificaciones pendientes
        /// </summary>
        /// <returns></returns>
        public DataTable GetNotificacionesUsuarioPublishing()
        {
            return (new NotificarUsuarioPublishingDataAccess()).GetNotificarUsuario().Tables[0];
        }

        /// <summary>
        /// Actualiza el estado de la notificación 
        /// seteandola como enviada
        /// </summary>
        /// <param name="idNotificacion"></param>
        public void ActualizarEnvioNotificacion(int idNotificacion)
        {
            (new NotificarUsuarioPublishingDataAccess()).ActualizarEnvioNotificacion(idNotificacion);
        }

        /// <summary>
        /// Persiste la notificación para el usuario solo si este requiere aprobación
        /// esto pone la notificación en cola.
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void AddNotificacionUsuario(int idUsuarioIAEPublishing)
        {
            (new NotificarUsuarioPublishingDataAccess()).AddNotificarUsuario(idUsuarioIAEPublishing);
        }



    }
}
