using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Mencion
	/// </summary>
	public class MencionDataAccess : DataAccessComponent
	{
		private EntityAdapter<Mencion> _adapter = new EntityAdapter<Mencion>();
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
			mappings.Add("FirmaContrato","FirmaContrato");
			mappings.Add("Ts","ts");
			mappings.Add("Orden","Orden");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Mencion"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Mencion" /></param>
		/// <returns>Un objeto <see cref="Mencion"/>.</returns>
		public Mencion Get (int id)
		{
			Mencion mencion;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Mencion_Get_sp", id))
			{
				 mencion = this._adapter.ExecuteOne(reader, _mappings);
			}
			return mencion;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Mencion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Mencion> List()
		{
			ICollection<Mencion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Mencion_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Mencion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Mencion> GetList()
		{
			List<Mencion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Mencion_Sel_sp"))
			{
				objects = (List<Mencion>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Mencion.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Mencion> GetList(string value, string text)
		{
			List<Mencion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Mencion_Sel_sp"))
			{
				objects = (List<Mencion>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Mencion), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Mencion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Mencion_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Mencion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="mencion">El objeto <see cref="Mencion"/> a insertar.</param>
		public void Insert(Mencion mencion)
		{
			if(mencion == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Mencion_Ins_sp", mencion.Descripcion,mencion.FirmaContrato,mencion.Orden);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Mencion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="mencion">El objeto <see cref="Mencion"/> a actualizar.</param>
		public int Update(Mencion mencion)
		{
			if(mencion == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Mencion_Upd_sp", mencion.Id,mencion.Descripcion,mencion.FirmaContrato,mencion.Orden));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Mencion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Mencion" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Mencion_Del_sp", id));
		}
	}
}