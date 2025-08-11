using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Resources;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    /// <summary>
    /// Acceso a datos para la entidad AreaAcademica
    /// </summary>
    public class AreaAcademicaAccesoDatos : DataAccessComponent
    {
        private EntityAdapter<AreaAcademica> _adapter = new EntityAdapter<AreaAcademica>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("DescripcionCorta", "DescripcionCorta");
            mappings.Add("DescripcionInterna", "DescripcionInterna");
            mappings.Add("DescripcionExterna", "DescripcionExterna");
            mappings.Add("DescripcionIngles", "DescripcionExtIngles");
            mappings.Add("Ts", "ts");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="AreaAcademica"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="AreaAcademica" /></param>
        /// <returns>Un objeto <see cref="AreaAcademica"/>.</returns>
        public AreaAcademica Get(int id)
        {
            AreaAcademica areaAcademica;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("AreaAcademica_Get_sp", id))
            {
                areaAcademica = this._adapter.ExecuteOne(reader, _mappings);
            }
            return areaAcademica;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<AreaAcademica> GetByMaterialAcademico(int idMaterialAcademico)
        {
            List<AreaAcademica> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("AreaAcademica_ByMateiralAcademico_Sel_SP",idMaterialAcademico))
            {
                objects = (List<AreaAcademica>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<AreaAcademica> List()
        {
            ICollection<AreaAcademica> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("AreaAcademica_Sel_sp"))
            {
                objects = this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<AreaAcademica> GetList()
        {
            List<AreaAcademica> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("AreaAcademica_Sel_sp"))
            {
                objects = (List<AreaAcademica>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AreaAcademica.
        ///  e inserta un item especifico
        /// </summary>
        /// <param name="value">Valor del item a insertar</param>
        /// <param name="text">Texto del item a insertar</param>
        /// <returns>Un objeto List generico.</returns>
        public List<AreaAcademica> GetList(string value, string text)
        {
            List<AreaAcademica> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("AreaAcademica_Sel_sp"))
            {
                objects = (List<AreaAcademica>)this._adapter.Execute(reader, _mappings);
                this.AddItem(objects, typeof(AreaAcademica), value, text);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            DataSet ds = new DataSet(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            ds = db.ExecuteDataSet("AreaAcademica_Sel_sp");
            return (ds);
        }

        public DataTable GetDataTable(string descripcion)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("AreaAcademica_ByDescripcion_Sel_sp", descripcion).Tables[0];
        }


        public DataTable GetDataTable()
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("AreaAcademica_Sel_sp").Tables[0];
        }

        /// <summary>
        /// Inserta un objeto <see cref="AreaAcademica"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="areaAcademica">El objeto <see cref="AreaAcademica"/> a insertar.</param>
        public void Insert(AreaAcademica areaAcademica)
        {
            if (areaAcademica == null)
                throw new ArgumentException(this.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("AreaAcademica_Ins_sp", areaAcademica.DescripcionCorta, areaAcademica.DescripcionInterna, areaAcademica.DescripcionExterna,areaAcademica.DescripcionIngles);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="AreaAcademica"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="areaAcademica">El objeto <see cref="AreaAcademica"/> a actualizar.</param>
        public int Update(AreaAcademica areaAcademica)
        {
            if (areaAcademica == null)
                throw new ArgumentException(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            return (db.ExecuteNonQuery("AreaAcademica_Upd_sp", areaAcademica.Id, areaAcademica.DescripcionCorta, areaAcademica.DescripcionInterna, areaAcademica.DescripcionExterna, areaAcademica.Ts,areaAcademica.DescripcionIngles));
        }

        /// <summary>
        /// Elimina un objeto <see cref="AreaAcademica"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="AreaAcademica" /></param>
        public int Delete(int id)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try{
                return (db.ExecuteNonQuery("AreaAcademica_Del_sp", id));
            }
            catch (SqlException ex){
                if (ex.Number == Constantes.SQL_ERROR_FK)
                    throw new Exception(WebConfigEntity.GetValueByKay(KEYs.MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES));
                else
                    throw new Exception(ex.Message);
            }
            catch (Exception ex){
                throw ex;
            }
        }
    }
}