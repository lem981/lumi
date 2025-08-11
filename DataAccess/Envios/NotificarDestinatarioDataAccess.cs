using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;


namespace Lumini.DataAccess.Envios
{
    public class NotificarDestinatarioDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<NotificarDestinatario> _adapter = new EntityAdapter<NotificarDestinatario>();


        private static PropertyMappingCollection MappingNotificacion()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("TipoDocumento", "TipoDocumento");
            mappings.Add("Documento", "Documento");
            mappings.Add("IdEnvio", "IdEnvio");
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
        public DataSet GetNotificacionesPendientes(string usuarioCalidad)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataSet result = new DataSet();
            using (DataSet dset = _db.ExecuteDataSet("Envio_Destinatario_Notificacion_Pendientes_sp", DBNull.Value, usuarioCalidad))
            {
                result = dset;
            }
            return result;
        }

        /// <param name="destinatario"></param>
        public NotificarDestinatario Get(Destinatario destinatario)
        {
            NotificarDestinatario notificarDestinatario;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Destinatario_Notificacion_Get_sp", DBNull.Value, destinatario.TipoDocumento, destinatario.Documento, destinatario.IdEnvio))
            {
                notificarDestinatario = (NotificarDestinatario)this._adapter.ExecuteOne(reader, MappingNotificacion());
            }

            return notificarDestinatario;
        }
      

        /// <summary>
        /// Retorna el dataset para las notificaciones por Materias 
        /// que requieren aprobacion Publishing
        /// </summary>
        /// <returns></returns>
        public DataSet GetNotificarUsuarioXMaterias(string usuarioCalidad)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataSet result = new DataSet();
            using (DataSet dset = _db.ExecuteDataSet("Envio_Destinatario_Notificacion_PorMaterias_Get_sp", DBNull.Value, usuarioCalidad))
            {
                result = dset;
            }
            return result;
        }

        /// <summary>
        /// Actualiza el estado de la notificación marcandola
        /// como enviada
        /// </summary>
        /// <param name="id"></param>
        /// <param name="enviado"></param>
        /// <param name="email"></param>
        /// <param name="fechaAlta"></param>
        /// <param name="fechaEnvio"></param>
        public void Update(int id, bool enviado, string email, DateTime? fechaAlta, DateTime? fechaEnvio)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_Destinatario_Notificacion_Upd_sp", id, enviado, email, fechaAlta, fechaEnvio);
        }

        /// <summary>
        /// Elimina notificación
        /// </summary>
        /// <param name="idDestinatario"></param>
        public int Delete(int idDestinatario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_Destinatario_Notificacion_Del_sp", idDestinatario));
            }
            catch (SqlException ex)
            {
                if (ex.Number == Constantes.SQL_ERROR_FK)
                    throw new Exception(Lumini.BusinessEntities.WebConfigEntity.GetValueByKay(Lumini.BusinessEntities.KEYs.MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES));
                else
                    throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserta una nueva notificación de usuario a la cola de notificaciones
        /// </summary>
        /// <param name="destinatario"></param>
        public void Insert(Destinatario destinatario)
        {
            //TODO : cambiar el parametro mail de pablo
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_Destinatario_Notificacion_Ins_sp", destinatario.TipoDocumento, destinatario.Documento, destinatario.IdEnvio, false,destinatario.EMail, DateTime.Now, DBNull.Value);
        }

        /// <param name="idDestinatario"></param>
        /// <param name="IdEnvio"></param>
        /// <param name="enviado"></param>
        public void ActualizarDestinatarioEnviado(int idDestinatario, int IdEnvio, bool enviado)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_Destinatario_Enviado_upd_sp", idDestinatario, IdEnvio,enviado);
        }
    }
}
