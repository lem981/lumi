using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad TipoPago
	/// </summary>
	public class TipoPagoDataAccess : DataAccessComponent
	{
		private EntityAdapter<TipoPago> _adapter = new EntityAdapter<TipoPago>();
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
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="TipoPago"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoPago" /></param>
		/// <returns>Un objeto <see cref="TipoPago"/>.</returns>
		public TipoPago Get (int id)
		{
			TipoPago tipoPago;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoPago_Get_sp", id))
			{
				 tipoPago = this._adapter.ExecuteOne(reader, _mappings);
			}
			return tipoPago;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoPago.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoPago> List()
		{
			ICollection<TipoPago> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoPago_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoPago.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoPago> GetList()
		{
			List<TipoPago> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoPago_Sel_sp"))
			{
				objects = (List<TipoPago>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoPago.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoPago> GetList(string value, string text)
		{
			List<TipoPago> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoPago_Sel_sp"))
			{
				objects = (List<TipoPago>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(TipoPago), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoPago.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("TipoPago_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoPago"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoPago">El objeto <see cref="TipoPago"/> a insertar.</param>
		public void Insert(TipoPago tipoPago)
		{
			if(tipoPago == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("TipoPago_Ins_sp", tipoPago.Descripcion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoPago"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoPago">El objeto <see cref="TipoPago"/> a actualizar.</param>
		public int Update(TipoPago tipoPago)
		{
			if(tipoPago == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoPago_Upd_sp", tipoPago.Id,tipoPago.Descripcion));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoPago"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoPago" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoPago_Del_sp", id));
		}
	}
}