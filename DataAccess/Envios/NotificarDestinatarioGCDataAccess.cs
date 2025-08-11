using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Lumini.BusinessEntities.Envios;

namespace Lumini.DataAccess.Envios
{
    public class NotificarDestinatarioGCDataAccess
    {
        /// <summary>
        /// Retorna el dataset para las notificaciones de usuario 
        /// que requieren aprobacion Publishing
        /// </summary>
        /// <returns></returns>
        public DataSet GetNotificarUsuario()
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataSet result = new DataSet();
            using (DataSet dset = _db.ExecuteDataSet("Envio_Destinatario_GC_Notificacion_Get_sp", DBNull.Value))
            {
                result = dset;
            }
            return result;
        }

        /// <summary>
        /// Actualiza el estado de la notificación marcandola
        /// como enviada
        /// </summary>
        /// <param name="idNotificacion"></param>
        public void ActualizarEnvioNotificacion(int id)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_Destinatario_GC_Notificacion_Upd_sp", id, DateTime.Now);
        }

        /// <summary>
        /// Inserta una nueva notificación de usuario a la cola de notificaciones
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void AddNotificarUsuario(Destinatario destinatario, int idEnvio,string body)
        {
            //TODO : cambiar el parametro mail de pablo
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_Destinatario_GC_Notificacion_Ins_sp", destinatario.TipoDocumento, destinatario.Documento, idEnvio, false, destinatario.EMail, DateTime.Now, DBNull.Value,body);
        }
    }
}
