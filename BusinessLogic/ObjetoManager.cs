using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Objeto
	/// </summary>
	public class ObjetoManager : BusinessLogicComponent
	{
		private ObjetoDataAccess _objetoDataAccess = new ObjetoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="Objeto"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Objeto" /></param>
		/// <returns>Un objeto <see cref="Objeto"/>.</returns>
		public Objeto Get(int id)
		{
			return this._objetoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Objeto> List()
		{
			return this._objetoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Objeto.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Objeto> GetList()
		{
			return this._objetoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Objeto.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Objeto> GetList(string value, string text)
	        {
			return this._objetoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Objeto.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Objeto> GetListWithAllItem()
	        {
			return this._objetoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Objeto.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Objeto> GetList(string valueMember, string displayMember, string value, string text)
		{
			_objetoDataAccess.displayMember = displayMember;
			_objetoDataAccess.valueMember = valueMember;
			return this._objetoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._objetoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Objeto"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="objeto">El objeto <see cref="Objeto"/> a insertar.</param>
		public void Insert(Objeto objeto)
		{
			this._objetoDataAccess.Insert(objeto);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Objeto"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="objeto">El objeto <see cref="Objeto"/> a actualizar.</param>
		public void Update(Objeto objeto)
		{
			int rowsAffected = this._objetoDataAccess.Update(objeto);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Objeto"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Objeto" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._objetoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}