using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad HistoriaUsuario
	/// </summary>
	public class HistoriaUsuarioDataAccess : DataAccessComponent
	{
		private EntityAdapter<HistoriaUsuario> _adapter = new EntityAdapter<HistoriaUsuario>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","HistoriaUsuario_Id");
			mappings.Add("UsuarioId","Usuario_Id");
			mappings.Add("Password","HistoriaUsuario_Password");
			mappings.Add("FechaCreacion","HistoriaUsuario_FechaCreacion");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="HistoriaUsuario"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="HistoriaUsuario" /></param>
		/// <returns>Un objeto <see cref="HistoriaUsuario"/>.</returns>
		public HistoriaUsuario Get (short id)
		{
			HistoriaUsuario historiaUsuario;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("HistoriaUsuario_Get_sp", id))
			{
				 historiaUsuario = this._adapter.ExecuteOne(reader, _mappings);
			}
			return historiaUsuario;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as HistoriaUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<HistoriaUsuario> List()
		{
			ICollection<HistoriaUsuario> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("HistoriaUsuario_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as HistoriaUsuario.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<HistoriaUsuario> GetList()
		{
			List<HistoriaUsuario> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("HistoriaUsuario_Sel_sp"))
			{
				objects = (List<HistoriaUsuario>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as HistoriaUsuario.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<HistoriaUsuario> GetList(string value, string text)
		{
			List<HistoriaUsuario> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("HistoriaUsuario_Sel_sp"))
			{
				objects = (List<HistoriaUsuario>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(HistoriaUsuario), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as HistoriaUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("HistoriaUsuario_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="HistoriaUsuario"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="historiaUsuario">El objeto <see cref="HistoriaUsuario"/> a insertar.</param>
		public void Insert(HistoriaUsuario historiaUsuario)
		{
			if(historiaUsuario == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
            string _strPass = Common.Encryptation.Encrypt(historiaUsuario.Password);
			db.ExecuteScalar("HistoriaUsuario_Ins_sp", historiaUsuario.UsuarioId,_strPass,historiaUsuario.FechaCreacion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="HistoriaUsuario"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="historiaUsuario">El objeto <see cref="HistoriaUsuario"/> a actualizar.</param>
		public int Update(HistoriaUsuario historiaUsuario)
		{
			if(historiaUsuario == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("HistoriaUsuario_Upd_sp", historiaUsuario.Id,historiaUsuario.UsuarioId,historiaUsuario.Password,historiaUsuario.FechaCreacion));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="HistoriaUsuario"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="HistoriaUsuario" /></param>
		public int Delete (short id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("HistoriaUsuario_Del_sp", id));
		}
	}
}