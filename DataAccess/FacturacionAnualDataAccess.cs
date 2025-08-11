using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad FacturacionAnual
	/// </summary>
	public class FacturacionAnualDataAccess : DataAccessComponent
	{
		private EntityAdapter<FacturacionAnual> _adapter = new EntityAdapter<FacturacionAnual>();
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
		/// Retorna un objeto <see cref="FacturacionAnual"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="FacturacionAnual" /></param>
		/// <returns>Un objeto <see cref="FacturacionAnual"/>.</returns>
		public FacturacionAnual Get (int id)
		{
			FacturacionAnual facturacionAnual;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FacturacionAnual_Get_sp", id))
			{
				 facturacionAnual = this._adapter.ExecuteOne(reader, _mappings);
			}
			return facturacionAnual;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as FacturacionAnual.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<FacturacionAnual> List()
		{
			ICollection<FacturacionAnual> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FacturacionAnual_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FacturacionAnual.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FacturacionAnual> GetList()
		{
			List<FacturacionAnual> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FacturacionAnual_Sel_sp"))
			{
				objects = (List<FacturacionAnual>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FacturacionAnual.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<FacturacionAnual> GetList(string value, string text)
		{
			List<FacturacionAnual> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("FacturacionAnual_Sel_sp"))
			{
				objects = (List<FacturacionAnual>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(FacturacionAnual), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as FacturacionAnual.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("FacturacionAnual_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="FacturacionAnual"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="facturacionAnual">El objeto <see cref="FacturacionAnual"/> a insertar.</param>
		public void Insert(FacturacionAnual facturacionAnual)
		{
			if(facturacionAnual == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("FacturacionAnual_Ins_sp", facturacionAnual.Descripcion,facturacionAnual.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="FacturacionAnual"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="facturacionAnual">El objeto <see cref="FacturacionAnual"/> a actualizar.</param>
		public int Update(FacturacionAnual facturacionAnual)
		{
			if(facturacionAnual == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("FacturacionAnual_Upd_sp", facturacionAnual.Id,facturacionAnual.Descripcion,facturacionAnual.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="FacturacionAnual"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="FacturacionAnual" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("FacturacionAnual_Del_sp", id));
		}
	}
}