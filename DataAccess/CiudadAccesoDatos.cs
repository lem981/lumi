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
	/// Acceso a datos para la entidad Ciudad
	/// </summary>
	public class CiudadAccesoDatos : DataAccessComponent
	{
		private EntityAdapter<Ciudad> _adapter = new EntityAdapter<Ciudad>();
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
			mappings.Add("IdPais","Id_Pais");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Ciudad"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Ciudad" /></param>
		/// <returns>Un objeto <see cref="Ciudad"/>.</returns>
		public Ciudad Get (int id)
		{
			Ciudad ciudad;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Ciudad_Get_sp", id))
			{
				 ciudad = this._adapter.ExecuteOne(reader, _mappings);
			}
			return ciudad;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Ciudad.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Ciudad> List()
		{
			ICollection<Ciudad> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Ciudad_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Ciudad.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Ciudad> GetList()
		{
			List<Ciudad> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Ciudad_Sel_sp"))
			{
				objects = (List<Ciudad>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Ciudad.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Ciudad> GetList(string value, string text)
		{
			List<Ciudad> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Ciudad_Sel_sp"))
			{
				objects = (List<Ciudad>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Ciudad), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Ciudad.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Ciudad_Sel_sp");
			return(ds);
		}

        /// <summary>
        /// Retorna el datatable de ciudad
        /// </summary>
        /// <returns></returns>
        public DataTable GetDataTable(string descripcion, int? idPais)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Ciudad_Sel_Grid_sp", descripcion, idPais).Tables[0];
        }

        /// <summary>
        /// Retorna el datatable de ciudad
        /// </summary>
        /// <returns></returns>
        public DataTable GetDataTable()
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Ciudad_Sel_sp").Tables[0];
        }

        /// <summary>
		/// Inserta un objeto <see cref="Ciudad"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="ciudad">El objeto <see cref="Ciudad"/> a insertar.</param>
		public void Insert(Ciudad ciudad)
		{
			if(ciudad == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Ciudad_Ins_sp", ciudad.Descripcion,ciudad.IdPais);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Ciudad"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="ciudad">El objeto <see cref="Ciudad"/> a actualizar.</param>
		public int Update(Ciudad ciudad)
		{
			if(ciudad == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Ciudad_Upd_sp", ciudad.Id,ciudad.Descripcion,ciudad.IdPais,ciudad.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Ciudad"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Ciudad" /></param>
		public int Delete (int id)
		{
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Ciudad_Del_sp", id));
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