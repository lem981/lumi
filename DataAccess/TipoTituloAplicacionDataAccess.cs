using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad TipoTituloAplicacion
	/// </summary>
	public class TipoTituloAplicacionDataAccess : DataAccessComponent
	{
		private EntityAdapter<TipoTituloAplicacion> _adapter = new EntityAdapter<TipoTituloAplicacion>();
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
		/// Retorna un objeto <see cref="TipoTituloAplicacion"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoTituloAplicacion" /></param>
		/// <returns>Un objeto <see cref="TipoTituloAplicacion"/>.</returns>
		public TipoTituloAplicacion Get (int id)
		{
			TipoTituloAplicacion tipoTituloAplicacion;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoTituloAplicacion_Get_sp", id))
			{
				 tipoTituloAplicacion = this._adapter.ExecuteOne(reader, _mappings);
			}
			return tipoTituloAplicacion;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoTituloAplicacion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoTituloAplicacion> List()
		{
			ICollection<TipoTituloAplicacion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoTituloAplicacion_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoTituloAplicacion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoTituloAplicacion> GetList()
		{
			List<TipoTituloAplicacion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoTituloAplicacion_Sel_sp"))
			{
				objects = (List<TipoTituloAplicacion>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoTituloAplicacion.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoTituloAplicacion> GetList(string value, string text)
		{
			List<TipoTituloAplicacion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoTituloAplicacion_Sel_sp"))
			{
				objects = (List<TipoTituloAplicacion>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(TipoTituloAplicacion), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoTituloAplicacion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("TipoTituloAplicacion_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoTituloAplicacion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoTituloAplicacion">El objeto <see cref="TipoTituloAplicacion"/> a insertar.</param>
		public void Insert(TipoTituloAplicacion tipoTituloAplicacion)
		{
			if(tipoTituloAplicacion == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("TipoTituloAplicacion_Ins_sp", tipoTituloAplicacion.Descripcion,tipoTituloAplicacion.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoTituloAplicacion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoTituloAplicacion">El objeto <see cref="TipoTituloAplicacion"/> a actualizar.</param>
		public int Update(TipoTituloAplicacion tipoTituloAplicacion)
		{
			if(tipoTituloAplicacion == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoTituloAplicacion_Upd_sp", tipoTituloAplicacion.Id,tipoTituloAplicacion.Descripcion,tipoTituloAplicacion.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoTituloAplicacion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoTituloAplicacion" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoTituloAplicacion_Del_sp", id));
		}
	}
}