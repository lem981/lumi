using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Estado
	/// </summary>
	public class EstadoManager : BusinessLogicComponent
	{
		private EstadoDataAccess _estadoDataAccess = new EstadoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="Estado"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Estado" /></param>
		/// <returns>Un objeto <see cref="Estado"/>.</returns>
		public Estado Get(int id)
		{
			return this._estadoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Estado.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Estado> List()
		{
			return this._estadoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Estado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Estado> GetList()
		{
			return this._estadoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Estado.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Estado> GetList(string value, string text)
	        {
			return this._estadoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Estado.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Estado> GetListWithAllItem()
	        {
			return this._estadoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Estado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Estado> GetList(string valueMember, string displayMember, string value, string text)
		{
			_estadoDataAccess.displayMember = displayMember;
			_estadoDataAccess.valueMember = valueMember;
			return this._estadoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Estado.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._estadoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Estado"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estado">El objeto <see cref="Estado"/> a insertar.</param>
		public void Insert(Estado estado)
		{
			this._estadoDataAccess.Insert(estado);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Estado"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="estado">El objeto <see cref="Estado"/> a actualizar.</param>
		public void Update(Estado estado)
		{
			int rowsAffected = this._estadoDataAccess.Update(estado);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Estado"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Estado" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._estadoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}