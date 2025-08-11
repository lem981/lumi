using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Estado
	/// </summary>
	public class EstadoDataAccess : DataAccessComponent
	{
		private EntityAdapter<Estado> _adapter = new EntityAdapter<Estado>();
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
		/// Retorna un objeto <see cref="Estado"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Estado" /></param>
		/// <returns>Un objeto <see cref="Estado"/>.</returns>
		public Estado Get (int id)
		{
			Estado estado;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Estado_Get_sp", id))
			{
				 estado = this._adapter.ExecuteOne(reader, _mappings);
			}
			return estado;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Estado.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Estado> List()
		{
			ICollection<Estado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Estado_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Estado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Estado> GetList()
		{
			List<Estado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Estado_Sel_sp"))
			{
				objects = (List<Estado>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Estado.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Estado> GetList(string value, string text)
		{
			List<Estado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Estado_Sel_sp"))
			{
				objects = (List<Estado>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Estado), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Estado.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Estado_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Estado"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estado">El objeto <see cref="Estado"/> a insertar.</param>
		public void Insert(Estado estado)
		{
			if(estado == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Estado_Ins_sp", estado.Descripcion,estado.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Estado"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estado">El objeto <see cref="Estado"/> a actualizar.</param>
		public int Update(Estado estado)
		{
			if(estado == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Estado_Upd_sp", estado.Id,estado.Descripcion,estado.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Estado"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Estado" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Estado_Del_sp", id));
		}
	}
}