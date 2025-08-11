using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad EstadoPedido
	/// </summary>
	public class EstadoPedidoDataAccess : DataAccessComponent
	{
		private EntityAdapter<EstadoPedido> _adapter = new EntityAdapter<EstadoPedido>();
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
		/// Retorna un objeto <see cref="EstadoPedido"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="EstadoPedido" /></param>
		/// <returns>Un objeto <see cref="EstadoPedido"/>.</returns>
		public EstadoPedido Get (int id)
		{
			EstadoPedido estadoPedido;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("EstadoPedido_Get_sp", id))
			{
				 estadoPedido = this._adapter.ExecuteOne(reader, _mappings);
			}
			return estadoPedido;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as EstadoPedido.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<EstadoPedido> List()
		{
			ICollection<EstadoPedido> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("EstadoPedido_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as EstadoPedido.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<EstadoPedido> GetList()
		{
			List<EstadoPedido> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("EstadoPedido_Sel_sp"))
			{
				objects = (List<EstadoPedido>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as EstadoPedido.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<EstadoPedido> GetList(string value, string text)
		{
			List<EstadoPedido> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("EstadoPedido_Sel_sp"))
			{
				objects = (List<EstadoPedido>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(EstadoPedido), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as EstadoPedido.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("EstadoPedido_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="EstadoPedido"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estadoPedido">El objeto <see cref="EstadoPedido"/> a insertar.</param>
		public void Insert(EstadoPedido estadoPedido)
		{
			if(estadoPedido == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("EstadoPedido_Ins_sp", estadoPedido.Descripcion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="EstadoPedido"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estadoPedido">El objeto <see cref="EstadoPedido"/> a actualizar.</param>
		public int Update(EstadoPedido estadoPedido)
		{
			if(estadoPedido == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("EstadoPedido_Upd_sp", estadoPedido.Id,estadoPedido.Descripcion));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="EstadoPedido"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="EstadoPedido" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("EstadoPedido_Del_sp", id));
		}
	}
}