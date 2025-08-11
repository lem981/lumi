using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad PedidoIAEPublishingHistoricoEstado
	/// </summary>
	public class PedidoIAEPublishingHistoricoEstadoDataAccess : DataAccessComponent
	{
		private EntityAdapter<PedidoIAEPublishingHistoricoEstado> _adapter = new EntityAdapter<PedidoIAEPublishingHistoricoEstado>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("IdPedidoIAEPublishing","Id_PedidoIAEPublishing");
			mappings.Add("IdEstadoPedido","Id_EstadoPedido");
			mappings.Add("Usuario","Usuario");
			mappings.Add("Fecha","Fecha");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/>, segun su primary key.
		/// </summary>
		
		/// <returns>Un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/>.</returns>
		public PedidoIAEPublishingHistoricoEstado Get ()//()
		{
			//PedidoIAEPublishingHistoricoEstado pedidoIAEPublishingHistoricoEstado;
			Database db = DatabaseFactory.CreateDatabase();
			//using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishingHistoricoEstado_Get_sp", ))
			{
				// pedidoIAEPublishingHistoricoEstado = this._adapter.ExecuteOne(reader, _mappings);
			}
			return null; //return pedidoIAEPublishingHistoricoEstado;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<PedidoIAEPublishingHistoricoEstado> List()
		{
			ICollection<PedidoIAEPublishingHistoricoEstado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishingHistoricoEstado_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPublishingHistoricoEstado> GetList()
		{
			List<PedidoIAEPublishingHistoricoEstado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishingHistoricoEstado_Sel_sp"))
			{
				objects = (List<PedidoIAEPublishingHistoricoEstado>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishingHistoricoEstado.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPublishingHistoricoEstado> GetList(string value, string text)
		{
			List<PedidoIAEPublishingHistoricoEstado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PedidoIAEPublishingHistoricoEstado_Sel_sp"))
			{
				objects = (List<PedidoIAEPublishingHistoricoEstado>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(PedidoIAEPublishingHistoricoEstado), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("PedidoIAEPublishingHistoricoEstado_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPublishingHistoricoEstado">El objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> a insertar.</param>
		public void Insert(PedidoIAEPublishingHistoricoEstado pedidoIAEPublishingHistoricoEstado)
		{
			if(pedidoIAEPublishingHistoricoEstado == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("PedidoIAEPublishingHistoricoEstado_Ins_sp", pedidoIAEPublishingHistoricoEstado.IdPedidoIAEPublishing,pedidoIAEPublishingHistoricoEstado.IdEstadoPedido,pedidoIAEPublishingHistoricoEstado.Usuario,pedidoIAEPublishingHistoricoEstado.Fecha);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPublishingHistoricoEstado">El objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> a actualizar.</param>
		public int Update(PedidoIAEPublishingHistoricoEstado pedidoIAEPublishingHistoricoEstado)
		{
			if(pedidoIAEPublishingHistoricoEstado == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("PedidoIAEPublishingHistoricoEstado_Upd_sp", pedidoIAEPublishingHistoricoEstado.IdPedidoIAEPublishing,pedidoIAEPublishingHistoricoEstado.IdEstadoPedido,pedidoIAEPublishingHistoricoEstado.Usuario,pedidoIAEPublishingHistoricoEstado.Fecha));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		
		public int Delete ()//()
		{
			Database db = DatabaseFactory.CreateDatabase();
			return 0; //return(db.ExecuteNonQuery("PedidoIAEPublishingHistoricoEstado_Del_sp", ));
		}
	}
}