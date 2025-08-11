using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad CantidadEmpleados
	/// </summary>
	public class CantidadEmpleadosDataAccess : DataAccessComponent
	{
		private EntityAdapter<CantidadEmpleados> _adapter = new EntityAdapter<CantidadEmpleados>();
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
		/// Retorna un objeto <see cref="CantidadEmpleados"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="CantidadEmpleados" /></param>
		/// <returns>Un objeto <see cref="CantidadEmpleados"/>.</returns>
		public CantidadEmpleados Get (int id)
		{
			CantidadEmpleados cantidadEmpleados;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("CantidadEmpleados_Get_sp", id))
			{
				 cantidadEmpleados = this._adapter.ExecuteOne(reader, _mappings);
			}
			return cantidadEmpleados;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as CantidadEmpleados.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<CantidadEmpleados> List()
		{
			ICollection<CantidadEmpleados> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("CantidadEmpleados_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as CantidadEmpleados.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<CantidadEmpleados> GetList()
		{
			List<CantidadEmpleados> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("CantidadEmpleados_Sel_sp"))
			{
				objects = (List<CantidadEmpleados>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as CantidadEmpleados.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<CantidadEmpleados> GetList(string value, string text)
		{
			List<CantidadEmpleados> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("CantidadEmpleados_Sel_sp"))
			{
				objects = (List<CantidadEmpleados>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(CantidadEmpleados), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as CantidadEmpleados.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("CantidadEmpleados_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="CantidadEmpleados"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="cantidadEmpleados">El objeto <see cref="CantidadEmpleados"/> a insertar.</param>
		public void Insert(CantidadEmpleados cantidadEmpleados)
		{
			if(cantidadEmpleados == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("CantidadEmpleados_Ins_sp", cantidadEmpleados.Descripcion,cantidadEmpleados.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="CantidadEmpleados"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="cantidadEmpleados">El objeto <see cref="CantidadEmpleados"/> a actualizar.</param>
		public int Update(CantidadEmpleados cantidadEmpleados)
		{
			if(cantidadEmpleados == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("CantidadEmpleados_Upd_sp", cantidadEmpleados.Id,cantidadEmpleados.Descripcion,cantidadEmpleados.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="CantidadEmpleados"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="CantidadEmpleados" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("CantidadEmpleados_Del_sp", id));
		}
	}
}