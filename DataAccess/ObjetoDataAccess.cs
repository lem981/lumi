using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Objeto
	/// </summary>
	public class ObjetoDataAccess : DataAccessComponent
	{
		private EntityAdapter<Objeto> _adapter = new EntityAdapter<Objeto>();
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
			mappings.Add("Nombre","Objeto_Nombre");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Objeto"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Objeto" /></param>
		/// <returns>Un objeto <see cref="Objeto"/>.</returns>
		public Objeto Get (int id)
		{
			Objeto objeto;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Objeto_Get_sp", id))
			{
				 objeto = this._adapter.ExecuteOne(reader, _mappings);
			}
			return objeto;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Objeto> List()
		{
			ICollection<Objeto> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Objeto_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Objeto.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Objeto> GetList()
		{
			List<Objeto> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Objeto_Sel_sp"))
			{
				objects = (List<Objeto>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Objeto.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Objeto> GetList(string value, string text)
		{
			List<Objeto> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Objeto_Sel_sp"))
			{
				objects = (List<Objeto>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Objeto), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Objeto_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Objeto"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="objeto">El objeto <see cref="Objeto"/> a insertar.</param>
		public void Insert(Objeto objeto)
		{
			if(objeto == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Objeto_Ins_sp", objeto.Id,objeto.Nombre);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Objeto"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="objeto">El objeto <see cref="Objeto"/> a actualizar.</param>
		public int Update(Objeto objeto)
		{
			if(objeto == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Objeto_Upd_sp", objeto.Id,objeto.Nombre));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Objeto"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Objeto" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Objeto_Del_sp", id));
		}
	}
}