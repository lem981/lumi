using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Industria
	/// </summary>
	public class IndustriaDataAccess : DataAccessComponent
	{
		private EntityAdapter<Industria> _adapter = new EntityAdapter<Industria>();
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
			mappings.Add("Codigo","Codigo");
			mappings.Add("Descripcion","Descripcion");
			mappings.Add("IdSectorEspecifico","Id_SectorEspecifico");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Industria"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Industria" /></param>
		/// <returns>Un objeto <see cref="Industria"/>.</returns>
		public Industria Get (int id)
		{
			Industria industria;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Industria_Get_sp", id))
			{
				 industria = this._adapter.ExecuteOne(reader, _mappings);
			}
			return industria;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Industria.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Industria> List()
		{
			ICollection<Industria> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Industria_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Industria.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Industria> GetList()
		{
			List<Industria> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Industria_Sel_sp"))
			{
				objects = (List<Industria>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Industria.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Industria> GetList(string value, string text)
		{
			List<Industria> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Industria_Sel_sp"))
			{
				objects = (List<Industria>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Industria), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Industria.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Industria_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Industria"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="industria">El objeto <see cref="Industria"/> a insertar.</param>
		public void Insert(Industria industria)
		{
			if(industria == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Industria_Ins_sp", industria.Codigo,industria.Descripcion,industria.IdSectorEspecifico,industria.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Industria"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="industria">El objeto <see cref="Industria"/> a actualizar.</param>
		public int Update(Industria industria)
		{
			if(industria == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Industria_Upd_sp", industria.Id,industria.Codigo,industria.Descripcion,industria.IdSectorEspecifico,industria.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Industria"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Industria" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Industria_Del_sp", id));
		}
	}
}