using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.EnviosDRM;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;


namespace Lumini.DataAccess.EnviosDRM
{
    public class NotificarDestinatarioDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<NotificarDestinatarioDRM> _adapter = new EntityAdapter<NotificarDestinatarioDRM>();


        private static PropertyMappingCollection MappingNotificacion()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("IdDestinatario", "IdDestinatario");
            mappings.Add("Enviado", "Enviado");
            mappings.Add("Email", "Email");
            mappings.Add("FechaAlta", "FechaAlta");
            mappings.Add("FechaEnvio", "FechaEnvio");
            return mappings;
        }


        /// <summary>
        /// Retorna el dataset para las notificaciones de usuario 
        /// que requieren aprobacion Publishing
        /// </summary>
        /// <returns></returns>
        public DataSet GetNotificacionesPendientes()
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataSet result = new DataSet();
            using (DataSet dset = _db.ExecuteDataSet("Envio_DRM_Destinatario_Notificacion_Pendientes_sp", DBNull.Value))
            {
                result = dset;
            }
            return result;
        }


        public NotificarDestinatarioDRM Get(DestinatarioDRM destinatario)
        {
            NotificarDestinatarioDRM notificarDestinatario = new NotificarDestinatarioDRM();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Destinatario_Notificacion_Get_sp", DBNull.Value, destinatario.IdDestinatario))
            {
                notificarDestinatario = (NotificarDestinatarioDRM)this._adapter.ExecuteOne(reader, MappingNotificacion());
            }

            return notificarDestinatario;
        }
      

        /// <summary>
        /// Retorna el dataset para las notificaciones por Materias 
        /// que requieren aprobacion Publishing
        /// </summary>
        /// <returns></returns>
        public DataSet GetNotificarUsuarioXMaterias()
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataSet result = new DataSet();
            using (DataSet dset = _db.ExecuteDataSet("Envio_DRM_Destinatario_Notificacion_PorMaterias_Get_sp", DBNull.Value))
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
        public void Update(int id, bool enviado, string email, DateTime? fechaAlta, DateTime? fechaEnvio)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_DRM_Destinatario_Notificacion_Upd_sp", id, enviado, email, fechaAlta, fechaEnvio);
        }

        /// <summary>
        /// Inserta una nueva notificación de usuario a la cola de notificaciones
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void Insert(DestinatarioDRM destinatario)
        {
            //TODO : cambiar el parametro mail de pablo
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_DRM_Destinatario_Notificacion_Ins_sp", destinatario.IdDestinatario, false, destinatario.Usuario != null && destinatario.Usuario.UsuarioID > 0 ? destinatario.Usuario.Email : destinatario.UsuarioPublishing.UsuarioEmail, DateTime.Now, DBNull.Value);
        }

        public void ActualizarDestinatarioEnviado(int idDestinatario, bool enviado)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_DRM_Destinatario_Enviado_upd_sp", idDestinatario, enviado);
        }
    }
}
