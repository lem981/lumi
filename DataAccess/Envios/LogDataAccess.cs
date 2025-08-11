using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Lumini.DataAccess.Envios
{
    public class LogDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<LogEnvio> _adapter = new EntityAdapter<LogEnvio>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("NombreUsuario", "NombreUsuario");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("FechaAprobacion", "FechaAprobacion");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="LogEnvio"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="LogEnvio" /></param>
        /// <returns>Un objeto <see cref="LogEnvio"/>.</returns>
        public LogEnvio Get(int id)
        {
            LogEnvio log;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Log_Get_sp", id))
            {
                log = this._adapter.ExecuteOne(reader, _mappings);
            }
            return log;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<LogEnvio> GetList()
        {
            List<LogEnvio> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Log_Get_sp"))
            {
                objects = (List<LogEnvio>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Inserta un objeto <see cref="LogEnvio"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="log">El objeto <see cref="LogEnvio"/> a insertar.</param>
        public void Insert(LogEnvio log)
        {
            if (log == null)
                throw new ArgumentException(this.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Log_Ins_sp", log.NombreUsuario, log.IdEnvio, log.FechaAprobacion);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="LogEnvio"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="log">El objeto <see cref="LogEnvio"/> a actualizar.</param>
        public int Update(LogEnvio log)
        {
            if (log == null)
                throw new ArgumentException(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            return (db.ExecuteNonQuery("Envio_Log_Upd_sp", log.NombreUsuario, log.IdEnvio, log.FechaAprobacion));
        }


        /// <summary>
        /// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Pais" /></param>
        public int Delete(int id)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_Log_Del_sp", id));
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

        public void Insert(LogError log) 
        {
            if (log == null)
                throw new ArgumentException(this.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Log_Error_Ins_sp", log.Fecha, log.MensajeError, log.StackTrace, log.TipoExcepcion,log.Mail,log.TipoDocumento,log.Documento,log.ADNickName,log.IdEnvio, log.Programa,log.Modulo);
        }


        public void InsertLogDownload(string xmlDescargas)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Log_Descargas_Ins_sp", xmlDescargas);
        }
    }
}
