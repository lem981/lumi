using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad HistoriaUsuario
	/// </summary>
	public class HistoriaUsuarioManager : BusinessLogicComponent
	{
		private HistoriaUsuarioDataAccess _historiaUsuarioDataAccess = new HistoriaUsuarioDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="HistoriaUsuario"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="HistoriaUsuario" /></param>
		/// <returns>Un objeto <see cref="HistoriaUsuario"/>.</returns>
		public HistoriaUsuario Get(short id)
		{
			return this._historiaUsuarioDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as HistoriaUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<HistoriaUsuario> List()
		{
			return this._historiaUsuarioDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as HistoriaUsuario.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<HistoriaUsuario> GetList()
		{
			return this._historiaUsuarioDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as HistoriaUsuario.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<HistoriaUsuario> GetList(string value, string text)
	        {
			return this._historiaUsuarioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as HistoriaUsuario.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<HistoriaUsuario> GetListWithAllItem()
	        {
			return this._historiaUsuarioDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as HistoriaUsuario.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<HistoriaUsuario> GetList(string valueMember, string displayMember, string value, string text)
		{
			_historiaUsuarioDataAccess.displayMember = displayMember;
			_historiaUsuarioDataAccess.valueMember = valueMember;
			return this._historiaUsuarioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as HistoriaUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._historiaUsuarioDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="HistoriaUsuario"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="historiaUsuario">El objeto <see cref="HistoriaUsuario"/> a insertar.</param>
		public void Insert(HistoriaUsuario historiaUsuario)
		{
			this._historiaUsuarioDataAccess.Insert(historiaUsuario);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="HistoriaUsuario"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="historiaUsuario">El objeto <see cref="HistoriaUsuario"/> a actualizar.</param>
		public void Update(HistoriaUsuario historiaUsuario)
		{
			int rowsAffected = this._historiaUsuarioDataAccess.Update(historiaUsuario);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="HistoriaUsuario"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="HistoriaUsuario" /></param>
		public void Delete(short id)
		{
			int rowsAffected = this._historiaUsuarioDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}