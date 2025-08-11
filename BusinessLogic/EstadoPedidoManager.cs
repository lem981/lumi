using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad EstadoPedido
	/// </summary>
	public class EstadoPedidoManager : BusinessLogicComponent
	{
		private EstadoPedidoDataAccess _estadoPedidoDataAccess = new EstadoPedidoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="EstadoPedido"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="EstadoPedido" /></param>
		/// <returns>Un objeto <see cref="EstadoPedido"/>.</returns>
		public EstadoPedido Get(int id)
		{
			return this._estadoPedidoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as EstadoPedido.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<EstadoPedido> List()
		{
			return this._estadoPedidoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as EstadoPedido.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<EstadoPedido> GetList()
		{
			return this._estadoPedidoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as EstadoPedido.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<EstadoPedido> GetList(string value, string text)
	        {
			return this._estadoPedidoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as EstadoPedido.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<EstadoPedido> GetListWithAllItem()
	        {
			return this._estadoPedidoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as EstadoPedido.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<EstadoPedido> GetList(string valueMember, string displayMember, string value, string text)
		{
			_estadoPedidoDataAccess.displayMember = displayMember;
			_estadoPedidoDataAccess.valueMember = valueMember;
			return this._estadoPedidoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as EstadoPedido.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._estadoPedidoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="EstadoPedido"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estadoPedido">El objeto <see cref="EstadoPedido"/> a insertar.</param>
		public void Insert(EstadoPedido estadoPedido)
		{
			this._estadoPedidoDataAccess.Insert(estadoPedido);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="EstadoPedido"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estadoPedido">El objeto <see cref="EstadoPedido"/> a actualizar.</param>
		public void Update(EstadoPedido estadoPedido)
		{
			int rowsAffected = this._estadoPedidoDataAccess.Update(estadoPedido);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="EstadoPedido"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="EstadoPedido" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._estadoPedidoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}