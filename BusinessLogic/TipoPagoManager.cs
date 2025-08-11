using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad TipoPago
	/// </summary>
	public class TipoPagoManager : BusinessLogicComponent
	{
		private TipoPagoDataAccess _tipoPagoDataAccess = new TipoPagoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="TipoPago"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoPago" /></param>
		/// <returns>Un objeto <see cref="TipoPago"/>.</returns>
		public TipoPago Get(int id)
		{
			return this._tipoPagoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoPago.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoPago> List()
		{
			return this._tipoPagoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoPago.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<TipoPago> GetList()
		{
			return this._tipoPagoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoPago.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoPago> GetList(string value, string text)
	        {
			return this._tipoPagoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoPago.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoPago> GetListWithAllItem()
	        {
			return this._tipoPagoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoPago.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoPago> GetList(string valueMember, string displayMember, string value, string text)
		{
			_tipoPagoDataAccess.displayMember = displayMember;
			_tipoPagoDataAccess.valueMember = valueMember;
			return this._tipoPagoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoPago.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._tipoPagoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoPago"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoPago">El objeto <see cref="TipoPago"/> a insertar.</param>
		public void Insert(TipoPago tipoPago)
		{
			this._tipoPagoDataAccess.Insert(tipoPago);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoPago"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoPago">El objeto <see cref="TipoPago"/> a actualizar.</param>
		public void Update(TipoPago tipoPago)
		{
			int rowsAffected = this._tipoPagoDataAccess.Update(tipoPago);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoPago"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoPago" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._tipoPagoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}