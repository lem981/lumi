using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Idioma
	/// </summary>
	public class IdiomaManager : BusinessLogicComponent
	{
		private IdiomaDataAccess _idiomaDataAccess = new IdiomaDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="Idioma"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Idioma" /></param>
		/// <returns>Un objeto <see cref="Idioma"/>.</returns>
		public Idioma Get(int id)
		{
			return this._idiomaDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Idioma.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Idioma> List()
		{
			return this._idiomaDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Idioma.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Idioma> GetList()
		{
			return this._idiomaDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Idioma.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Idioma> GetList(string value, string text)
	        {
			return this._idiomaDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Idioma.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Idioma> GetListWithAllItem()
	        {
			return this._idiomaDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Idioma.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Idioma> GetList(string valueMember, string displayMember, string value, string text)
		{
			_idiomaDataAccess.displayMember = displayMember;
			_idiomaDataAccess.valueMember = valueMember;
			return this._idiomaDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Idioma.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._idiomaDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Idioma"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="idioma">El objeto <see cref="Idioma"/> a insertar.</param>
		public void Insert(Idioma idioma)
		{
			this._idiomaDataAccess.Insert(idioma);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Idioma"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="idioma">El objeto <see cref="Idioma"/> a actualizar.</param>
		public void Update(Idioma idioma)
		{
			int rowsAffected = this._idiomaDataAccess.Update(idioma);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Idioma"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Idioma" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._idiomaDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}