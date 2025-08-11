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
    public class MaterialExtracurricularDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<MaterialExtracurricular> _adapter = new EntityAdapter<MaterialExtracurricular>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("ReferenciaAlDocumento", "ReferenciaAlDocumento");
            mappings.Add("Nombre", "Nombre");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="MaterialExtracurricular"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="MaterialExtracurricular" /></param>
        /// <returns>Un objeto <see cref="MaterialExtracurricular"/>.</returns>
        public MaterialExtracurricular Get(int EnvioId)
        {
            MaterialExtracurricular materialExtracurricular;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Material_Extracurricular_Get_sp", EnvioId, DBNull.Value))
            {
                materialExtracurricular = this._adapter.ExecuteOne(reader, _mappings);
            }

            if(materialExtracurricular != null)
                materialExtracurricular.SetUnModified();

            return materialExtracurricular;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialExtracurricular> GetList(int EnvioId)
        {
            List<MaterialExtracurricular> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Material_Extracurricular_Get_sp", EnvioId, DBNull.Value))
            {
                objects = (List<MaterialExtracurricular>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(m => m.SetUnModified());

            return objects;
        }

        /// <summary>
        /// Inserta un objeto <see cref="MaterialExtracurricular"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialExtracurricular">El objeto <see cref="MaterialExtracurricular"/> a insertar.</param>
        public void Insert(MaterialExtracurricular materialExtracurricular)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Material_Extracurricular_Ins_sp", materialExtracurricular.IdEnvio, materialExtracurricular.ReferenciaAlDocumento, materialExtracurricular.Nombre);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="MaterialExtracurricular"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialExtracurricular">El objeto <see cref="MaterialExtracurricular"/> a actualizar.</param>
        public void Update(MaterialExtracurricular materialExtracurricular)
        {
            if (materialExtracurricular == null)
                return;
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Envio_Material_Extracurricular_Upd_sp", materialExtracurricular.IdEnvio, materialExtracurricular.ReferenciaAlDocumento, materialExtracurricular.Nombre);
        }


        /// <summary>
        /// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Pais" /></param>
        public int Delete(MaterialExtracurricular materialExtracurricular)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_Material_Extracurricular_Del_sp", materialExtracurricular.IdEnvio));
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
