using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Idioma
	/// </summary>
	public class IdiomaDataAccess : DataAccessComponent
	{
		private EntityAdapter<Idioma> _adapter = new EntityAdapter<Idioma>();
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
			mappings.Add("DescripcionCorta","DescripcionCorta");
			mappings.Add("Descripcion","Descripcion");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Idioma"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Idioma" /></param>
		/// <returns>Un objeto <see cref="Idioma"/>.</returns>
		public Idioma Get (int id)
		{
			Idioma idioma;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Idioma_Get_sp", id))
			{
				 idioma = this._adapter.ExecuteOne(reader, _mappings);
			}
			return idioma;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Idioma.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Idioma> List()
		{
			ICollection<Idioma> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Idioma_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Idioma.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Idioma> GetList()
		{
			List<Idioma> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Idioma_Sel_sp"))
			{
				objects = (List<Idioma>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Idioma.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Idioma> GetList(string value, string text)
		{
			List<Idioma> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Idioma_Sel_sp"))
			{
				objects = (List<Idioma>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Idioma), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Idioma.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Idioma_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Idioma"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="idioma">El objeto <see cref="Idioma"/> a insertar.</param>
		public void Insert(Idioma idioma)
		{
			if(idioma == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Idioma_Ins_sp", idioma.DescripcionCorta,idioma.Descripcion,idioma.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Idioma"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="idioma">El objeto <see cref="Idioma"/> a actualizar.</param>
		public int Update(Idioma idioma)
		{
			if(idioma == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Idioma_Upd_sp", idioma.Id,idioma.DescripcionCorta,idioma.Descripcion,idioma.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Idioma"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Idioma" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Idioma_Del_sp", id));
		}
	}
}