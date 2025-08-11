using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad PedidoIAEPublishingHistoricoEstado
	/// </summary>
	public class PedidoIAEPublishingHistoricoEstadoManager : BusinessLogicComponent
	{
		private PedidoIAEPublishingHistoricoEstadoDataAccess _pedidoIAEPublishingHistoricoEstadoDataAccess = new PedidoIAEPublishingHistoricoEstadoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/>, segun su primary key.
		/// </summary>
		
		/// <returns>Un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/>.</returns>
		public PedidoIAEPublishingHistoricoEstado Get()
		{
			return this._pedidoIAEPublishingHistoricoEstadoDataAccess.Get();;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<PedidoIAEPublishingHistoricoEstado> List()
		{
			return this._pedidoIAEPublishingHistoricoEstadoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<PedidoIAEPublishingHistoricoEstado> GetList()
		{
			return this._pedidoIAEPublishingHistoricoEstadoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPublishingHistoricoEstado> GetList(string value, string text)
	        {
			return this._pedidoIAEPublishingHistoricoEstadoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPublishingHistoricoEstado> GetListWithAllItem()
	        {
			return this._pedidoIAEPublishingHistoricoEstadoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PedidoIAEPublishingHistoricoEstado> GetList(string valueMember, string displayMember, string value, string text)
		{
			_pedidoIAEPublishingHistoricoEstadoDataAccess.displayMember = displayMember;
			_pedidoIAEPublishingHistoricoEstadoDataAccess.valueMember = valueMember;
			return this._pedidoIAEPublishingHistoricoEstadoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as PedidoIAEPublishingHistoricoEstado.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._pedidoIAEPublishingHistoricoEstadoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPublishingHistoricoEstado">El objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> a insertar.</param>
		public void Insert(PedidoIAEPublishingHistoricoEstado pedidoIAEPublishingHistoricoEstado)
		{
			this._pedidoIAEPublishingHistoricoEstadoDataAccess.Insert(pedidoIAEPublishingHistoricoEstado);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pedidoIAEPublishingHistoricoEstado">El objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> a actualizar.</param>
		public void Update(PedidoIAEPublishingHistoricoEstado pedidoIAEPublishingHistoricoEstado)
		{
			int rowsAffected = this._pedidoIAEPublishingHistoricoEstadoDataAccess.Update(pedidoIAEPublishingHistoricoEstado);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="PedidoIAEPublishingHistoricoEstado"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		
		public void Delete()
		{
			int rowsAffected = this._pedidoIAEPublishingHistoricoEstadoDataAccess.Delete();
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}