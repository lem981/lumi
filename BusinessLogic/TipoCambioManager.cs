using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad TipoCambio
	/// </summary>
	public class TipoCambioManager : BusinessLogicComponent
	{
		private TipoCambioDataAccess _tipoCambioDataAccess = new TipoCambioDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="TipoCambio"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoCambio" /></param>
		/// <returns>Un objeto <see cref="TipoCambio"/>.</returns>
		public TipoCambio Get(int id)
		{
			return this._tipoCambioDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoCambio.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoCambio> List()
		{
			return this._tipoCambioDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoCambio.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<TipoCambio> GetList()
		{
			return this._tipoCambioDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoCambio.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoCambio> GetList(string value, string text)
	        {
			return this._tipoCambioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoCambio.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoCambio> GetListWithAllItem()
	        {
			return this._tipoCambioDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoCambio.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoCambio> GetList(string valueMember, string displayMember, string value, string text)
		{
			_tipoCambioDataAccess.displayMember = displayMember;
			_tipoCambioDataAccess.valueMember = valueMember;
			return this._tipoCambioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoCambio.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._tipoCambioDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoCambio"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoCambio">El objeto <see cref="TipoCambio"/> a insertar.</param>
		public void Insert(TipoCambio tipoCambio)
		{
			this._tipoCambioDataAccess.Insert(tipoCambio);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoCambio"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoCambio">El objeto <see cref="TipoCambio"/> a actualizar.</param>
		public void Update(TipoCambio tipoCambio)
		{
			int rowsAffected = this._tipoCambioDataAccess.Update(tipoCambio);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoCambio"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoCambio" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._tipoCambioDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}