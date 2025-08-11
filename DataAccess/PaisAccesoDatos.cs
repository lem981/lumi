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
	/// Acceso a datos para la entidad Pais
	/// </summary>
	public class PaisAccesoDatos : DataAccessComponent
	{
		private EntityAdapter<Pais> _adapter = new EntityAdapter<Pais>();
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
			mappings.Add("IdRegion","Id_Region");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Pais"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Pais" /></param>
		/// <returns>Un objeto <see cref="Pais"/>.</returns>
		public Pais Get (int id)
		{
			Pais pais;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Pais_Get_sp", id))
			{
				 pais = this._adapter.ExecuteOne(reader, _mappings);
			}
			return pais;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Pais.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Pais> List()
		{
			ICollection<Pais> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Pais_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Pais.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Pais> GetList()
		{
			List<Pais> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Pais_Sel_sp"))
			{
				objects = (List<Pais>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Pais.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Pais> GetList(string value, string text)
		{
			List<Pais> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Pais_Sel_sp"))
			{
				objects = (List<Pais>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Pais), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Pais.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Pais_Sel_sp");
			return(ds);
		}

        public DataTable GetDataTable(string descripcion, int? idRegion)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Pais_Sel_Grid_sp", descripcion, idRegion).Tables[0];
        }

        /// <summary>
		/// Inserta un objeto <see cref="Pais"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pais">El objeto <see cref="Pais"/> a insertar.</param>
		public void Insert(Pais pais)
		{
			if(pais == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Pais_Ins_sp", pais.Descripcion,pais.IdRegion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Pais"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pais">El objeto <see cref="Pais"/> a actualizar.</param>
		public int Update(Pais pais)
		{
			if(pais == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Pais_Upd_sp", pais.Id,pais.Descripcion,pais.IdRegion,pais.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Pais" /></param>
		public int Delete (int id)
		{
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Pais_Del_sp", id));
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