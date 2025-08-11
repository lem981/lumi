using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;

namespace Lumini.DataAccess.EnviosDRM
{
    public class AprobadorDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Aprobador> _adapter = new EntityAdapter<Aprobador>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdAprobador", "IdAprobador");
            mappings.Add("Apellido", "Apellido");
            mappings.Add("Nombre", "Nombre");
            mappings.Add("EMail", "E-Mail");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Aprobador"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Aprobador" /></param>
        /// <returns>Un objeto <see cref="Aprobador"/>.</returns>
        public Aprobador Get(int id)
        {
            Aprobador aprobador;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("AD_Aprobador_Get_sp", id))
            {
                aprobador = this._adapter.ExecuteOne(reader, _mappings);
            }

            return aprobador;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Aprobador> GetList()
        {
            List<Aprobador> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("AD_Aprobador_Get_sp"))
            {
                objects = (List<Aprobador>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Inserta un objeto <see cref="Aprobador"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="aprobador">El objeto <see cref="Aprobador"/> a insertar.</param>
        public void Insert(Aprobador aprobador)
        {
            if (aprobador == null)
                throw new ArgumentException(this.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("AD_Aprobador_Ins_sp", aprobador.IdAprobador, aprobador.Apellido, aprobador.Nombre, aprobador.EMail);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Aprobador"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="aprobador">El objeto <see cref="Aprobador"/> a actualizar.</param>
        public int Update(Aprobador aprobador)
        {
            if (aprobador == null)
                throw new ArgumentException(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            return (db.ExecuteNonQuery("AD_Aprobador_Upd_sp", aprobador.IdAprobador, aprobador.Apellido, aprobador.Nombre, aprobador.EMail));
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
                return (db.ExecuteNonQuery("AD_Aprobador_Del_sp", id));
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

    }
}
