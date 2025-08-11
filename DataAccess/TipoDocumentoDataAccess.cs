using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad TipoDocumento
	/// </summary>
	public class TipoDocumentoDataAccess : DataAccessComponent
	{
		private EntityAdapter<TipoDocumento> _adapter = new EntityAdapter<TipoDocumento>();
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
			mappings.Add("Nombre","Nombre");
            mappings.Add("AcronimoActiveDirectory", "AcronimoActiveDirectory");            
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="TipoDocumento"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoDocumento" /></param>
		/// <returns>Un objeto <see cref="TipoDocumento"/>.</returns>
		public TipoDocumento Get (int id)
		{
			TipoDocumento tipoDocumento;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoDocumento_Get_sp", id))
			{
				 tipoDocumento = this._adapter.ExecuteOne(reader, _mappings);
			}
			return tipoDocumento;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoDocumento.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoDocumento> List()
		{
			ICollection<TipoDocumento> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoDocumento_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoDocumento.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoDocumento> GetList()
		{
			List<TipoDocumento> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoDocumento_Sel_sp"))
			{
				objects = (List<TipoDocumento>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoDocumento.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoDocumento> GetList(string value, string text)
		{
			List<TipoDocumento> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoDocumento_Sel_sp"))
			{
				objects = (List<TipoDocumento>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(TipoDocumento), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoDocumento.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("TipoDocumento_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoDocumento"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoDocumento">El objeto <see cref="TipoDocumento"/> a insertar.</param>
		public void Insert(TipoDocumento tipoDocumento)
		{
			if(tipoDocumento == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("TipoDocumento_Ins_sp", tipoDocumento.Id,tipoDocumento.Nombre,tipoDocumento.AcronimoActiveDirectory);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoDocumento"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoDocumento">El objeto <see cref="TipoDocumento"/> a actualizar.</param>
		public int Update(TipoDocumento tipoDocumento)
		{
			if(tipoDocumento == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoDocumento_Upd_sp", tipoDocumento.Id,tipoDocumento.Nombre,tipoDocumento.AcronimoActiveDirectory));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoDocumento"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoDocumento" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoDocumento_Del_sp", id));
		}
	}
}