using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Region
	/// </summary>
	public class RegionAccesoDatos : DataAccessComponent
	{
		private EntityAdapter<Region> _adapter = new EntityAdapter<Region>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","Id");
			mappings.Add("Descripcion","Descripcion");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Region"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Region" /></param>
		/// <returns>Un objeto <see cref="Region"/>.</returns>
		public Region Get (int id)
		{
			Region region;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Region_Get_sp", id))
			{
				 region = this._adapter.ExecuteOne(reader, _mappings);
			}
			return region;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Region.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Region> List()
		{
			ICollection<Region> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Region_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Region.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Region> GetList()
		{
			List<Region> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Region_Sel_sp"))
			{
				objects = (List<Region>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Region.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Region> GetList(string value, string text)
		{
			List<Region> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Region_Sel_sp"))
			{
				objects = (List<Region>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Region), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Region.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Region_Sel_sp");
			return(ds);
		}

        /// <summary>
        /// Retorno el datatable Region según la descripción indicada
        /// </summary>
        /// <param name="descripcion"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string descripcion)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Region_ByDescripcion_Sel_sp", descripcion).Tables[0];
        }

        /// <summary>
		/// Inserta un objeto <see cref="Region"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="region">El objeto <see cref="Region"/> a insertar.</param>
		public void Insert(Region region)
		{
			if(region == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Region_Ins_sp", region.Descripcion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Region"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="region">El objeto <see cref="Region"/> a actualizar.</param>
		public int Update(Region region)
		{
			if(region == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Region_Upd_sp", region.Id,region.Descripcion,region.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Region"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Region" /></param>
		public int Delete (int id)
		{
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Region_Del_sp", id));
            }
            catch (SqlException ex)
            {
                if (ex.Number == Constantes.SQL_ERROR_FK)
                    throw new Exception(WebConfigEntity.GetValueByKay(KEYs.MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES));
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