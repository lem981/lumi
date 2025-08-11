using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad FuenteContexto
	/// </summary>
	public class FuenteContextoDataAccess : DataAccessComponent
	{
		private EntityAdapter<FuenteContexto> _adapter = new EntityAdapter<FuenteContexto>();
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
		/// Retorna un objeto <see cref="FuenteContexto"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="FuenteContexto" /></param>
		/// <returns>Un objeto <see cref="FuenteContexto"/>.</returns>
		public FuenteContexto Get (int id)
		{
			FuenteContexto fuenteContexto;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FuenteContexto_Get_sp", id))
			{
				 fuenteContexto = this._adapter.ExecuteOne(reader, _mappings);
			}
			return fuenteContexto;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as FuenteContexto.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<FuenteContexto> List()
		{
			ICollection<FuenteContexto> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FuenteContexto_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FuenteContexto.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FuenteContexto> GetList()
		{
			List<FuenteContexto> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FuenteContexto_Sel_sp"))
			{
				objects = (List<FuenteContexto>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FuenteContexto.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<FuenteContexto> GetList(string value, string text)
		{
			List<FuenteContexto> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FuenteContexto_Sel_sp"))
			{
				objects = (List<FuenteContexto>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(FuenteContexto), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as FuenteContexto.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("FuenteContexto_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="FuenteContexto"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="fuenteContexto">El objeto <see cref="FuenteContexto"/> a insertar.</param>
		public void Insert(FuenteContexto fuenteContexto)
		{
			if(fuenteContexto == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("FuenteContexto_Ins_sp", fuenteContexto.Descripcion,fuenteContexto.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="FuenteContexto"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="fuenteContexto">El objeto <see cref="FuenteContexto"/> a actualizar.</param>
		public int Update(FuenteContexto fuenteContexto)
		{
			if(fuenteContexto == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("FuenteContexto_Upd_sp", fuenteContexto.Id,fuenteContexto.Descripcion,fuenteContexto.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="FuenteContexto"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="FuenteContexto" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("FuenteContexto_Del_sp", id));
		}
	}
}