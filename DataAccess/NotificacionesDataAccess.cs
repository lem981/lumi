using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Common;

using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;


namespace Lumini.DataAccess
{
    public class NotificacionesDataAccess
    {

        private EntityAdapter<Notificaciones> _adapter = new EntityAdapter<Notificaciones>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "id");   
            mappings.Add("Id_DRM","idDRM");
            mappings.Add("FechaAlta","FechaAlta");
            mappings.Add("FechaEnvio","FechaEnvio");
            mappings.Add("Enviado", "Enviado");
            mappings.Add("Email_Recupero_Password", "email_RecuperoPassword");
            mappings.Add("ActualizarOPN","ActualizarOPN");
            return mappings;
        }

        /// <summary>
        /// Rertona el objeto Notificaciones correspondiente al id
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        public Notificaciones Get(int id)
        {
            Notificaciones entity;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Notificaciones_Get_SP", id))
            {
                entity = this._adapter.ExecuteOne(reader, _mappings);
            }
            return entity;
        }

        /// <summary>
        /// Retorna el listado de usuario CPGD a notificar
        /// </summary>
        /// <returns></returns>
        public DataSet GetUsuarioCPGDNotificaciones()
        {
            Database _db = DatabaseFactory.CreateDatabase();
            return _db.ExecuteDataSet("UsuarioNotificaciones_Drm_Manual_Sel");
        }

        /// <summary>
        /// Retorna las notificaciones correspondietes a drm manual o automático
        /// </summary>
        /// <param name="isManual"></param>
        /// <returns></returns>
        public DataSet GetNotificacionesEnvio(bool isManual, string usuario, string fecha,string titulo)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            return _db.ExecuteDataSet("Notificaciones_Envios_Sel", isManual,usuario,fecha,titulo);
        }

        /// <summary>
        /// Retona los datos para la notificación de drm manual
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public DataSet GetNotificacionesByUserCPGD(int userID)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            return _db.ExecuteDataSet("NotificacionesByUserCPGD_Sel", userID);
        }

        /// <summary>
        /// Retona la lista de OPN que han sido generados para el usuario indicado
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public DataSet GetListaOPNByUserCPGD(int userID)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            return _db.ExecuteDataSet("NotificacionesListaOPNByUserCPGD_Sel", userID);
        }

        /// <summary>
        /// Retorna la lista de Notificaciones
        /// </summary>
        /// <returns></returns>
        public List<Notificaciones> GetRecuperacionPassword()
        {
            List<Notificaciones> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Notificaciones_RecPassword_Sel"))
            {
                objects = (List<Notificaciones>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }        

        /// <summary>
        /// Retorna la lista de Notificaciones
        /// </summary>
        /// <returns></returns>
        public List<Notificaciones> GetList()
        {
            List<Notificaciones> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Notificaciones_Sel_SP"))
            {
                objects = (List<Notificaciones>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }


        /// <summary>
        /// Persiste la notificación de workflow
        /// </summary>
        /// <param name="nObjec"></param>
        public  void InsertNW(NotificacionesWorkflow nWorkFlow )
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("SP_NotificacionesWorkflow_Ins", nWorkFlow.idmaterial, nWorkFlow.fechaNotificacion, nWorkFlow.tipoNotificacion, nWorkFlow.estado, nWorkFlow.enviado);
        }

        /// <summary>
        /// Persiste la notificación en la db
        /// </summary>
        /// <param name="nObjec"></param>
        public void Insert(Notificaciones nObjec)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Notificaciones_Ins_SP", nObjec.Id_DRM, nObjec.Email_Recupero_Password,nObjec.ActualizarOPN);
        }
                                    
        /// <summary>
        /// Actualiza el estado de la notificación
        /// </summary>
        /// <param name="nObjec"></param>
        public void Update(Notificaciones nObjec)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Notificaciones_Upd_SP", nObjec.Id, DateTime.Now, true);
        }

        /// <summary>
        /// Actualiza el estado de la notificación
        /// </summary>
        /// <param name="nObjec"></param>
        public void Update(Notificaciones nObjec, bool Enviado)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Notificaciones_Upd_SP", nObjec.Id, DateTime.Now, Enviado);
        }

        /// <summary>
        /// Agrega la marca de actualización OPN en la tabla notificaciones
        /// </summary>
        /// <param name="idDRM"></param>
        public void NotificarActualizacionOPN(int idMaterial)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Notificaciones_Upd_OPN_Sp", idMaterial);
        }

        /// <summary>
        /// Actualiza el estado de la generación OPN en la tabla notificaciones
        /// </summary>
        /// <param name="idDRM"></param>
        public void ActualizarEstadoGeneracionOPN(Guid idDRM)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Notificaciones_Upd_Estado_Opn_Sp", idDRM);
        }

        /// <summary>
        /// Retorna el dataset con las notificaciones que requieren actualizar 
        /// los archivos OPN
        /// </summary>
        /// <returns></returns>
        public DataSet GetNotificacionesUpdateOPN()
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Notificaciones_GET_UPD_OPN_Sp");
        }



               /// <summary>
        /// Retorna el dataset con los IDDRM para borrar
        /// los archivos OPN
        /// </summary>
        /// <returns></returns>
        public DataSet GetOPNtoDElete()
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("OPNVENCIDOS_GET_Sp");
        }

    }

     

    

    public class NotificarUsuarioPublishingDataAccess
    {
        /// <summary>
        /// Retorna el dataset para las notificaciones de usuario 
        /// que requieren aprobacion Publishing
        /// </summary>
        /// <returns></returns>
        public DataSet GetNotificarUsuario()
        {
            Database _db = DatabaseFactory.CreateDatabase();
            return _db.ExecuteDataSet("NotificarUsuario_Sel_SP");
        }

        /// <summary>
        /// Actualiza el estado de la notificación marcandola
        /// como enviada
        /// </summary>
        /// <param name="idNotificacion"></param>
        public void ActualizarEnvioNotificacion(int idNotificacion)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("NotificarUsuario_Upd_Sp", idNotificacion);
        }

        /// <summary>
        /// Inserta una nueva notificación de usuario a la cola de notificaciones
        /// </summary>
        /// <param name="idUsuarioIAEPublishing"></param>
        public void AddNotificarUsuario(int idUsuarioIAEPublishing)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("NotificarUsuario_Ins_Sp", idUsuarioIAEPublishing);
        }
    }
}
