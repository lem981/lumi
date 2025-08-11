using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad TipoUsuario
	/// </summary>
	public class TipoUsuarioDataAccess : DataAccessComponent
	{
		private EntityAdapter<TipoUsuario> _adapter = new EntityAdapter<TipoUsuario>();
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
			mappings.Add("TipoUsuarioDefault","TipoUsuarioDefault");
			mappings.Add("RequiereAprobacion","RequiereAprobacion");
			mappings.Add("ExcentoDoNotCopy","ExcentoDoNotCopy");
			mappings.Add("IsPrecioDefault","IsPrecioDefault");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="TipoUsuario"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoUsuario" /></param>
		/// <returns>Un objeto <see cref="TipoUsuario"/>.</returns>
		public TipoUsuario Get (int id)
		{
			TipoUsuario tipoUsuario;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoUsuario_Get_sp", id))
			{
				 tipoUsuario = this._adapter.ExecuteOne(reader, _mappings);
			}
			return tipoUsuario;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoUsuario> List()
		{
			ICollection<TipoUsuario> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoUsuario_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoUsuario.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoUsuario> GetList()
		{
			List<TipoUsuario> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoUsuario_Sel_sp"))
			{
				objects = (List<TipoUsuario>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoUsuario.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoUsuario> GetList(string value, string text)
		{
			List<TipoUsuario> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoUsuario_Sel_sp"))
			{
				objects = (List<TipoUsuario>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(TipoUsuario), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("TipoUsuario_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoUsuario"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoUsuario">El objeto <see cref="TipoUsuario"/> a insertar.</param>
		public void Insert(TipoUsuario tipoUsuario)
		{
			if(tipoUsuario == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("TipoUsuario_Ins_sp", tipoUsuario.Descripcion,tipoUsuario.TipoUsuarioDefault,tipoUsuario.RequiereAprobacion,tipoUsuario.ExcentoDoNotCopy,tipoUsuario.IsPrecioDefault);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoUsuario"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoUsuario">El objeto <see cref="TipoUsuario"/> a actualizar.</param>
		public int Update(TipoUsuario tipoUsuario)
		{
			if(tipoUsuario == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoUsuario_Upd_sp", tipoUsuario.Id,tipoUsuario.Descripcion,tipoUsuario.TipoUsuarioDefault,tipoUsuario.RequiereAprobacion,tipoUsuario.ExcentoDoNotCopy,tipoUsuario.IsPrecioDefault));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoUsuario"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoUsuario" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoUsuario_Del_sp", id));
		}   
        
        
	}
}