using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad FuenteContexto
	/// </summary>
	public class FuenteContextoManager : BusinessLogicComponent
	{
		private FuenteContextoDataAccess _fuenteContextoDataAccess = new FuenteContextoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="FuenteContexto"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="FuenteContexto" /></param>
		/// <returns>Un objeto <see cref="FuenteContexto"/>.</returns>
		public FuenteContexto Get(int id)
		{
			return this._fuenteContextoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as FuenteContexto.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<FuenteContexto> List()
		{
			return this._fuenteContextoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FuenteContexto.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<FuenteContexto> GetList()
		{
			return this._fuenteContextoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FuenteContexto.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FuenteContexto> GetList(string value, string text)
	        {
			return this._fuenteContextoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FuenteContexto.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FuenteContexto> GetListWithAllItem()
	        {
			return this._fuenteContextoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FuenteContexto.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FuenteContexto> GetList(string valueMember, string displayMember, string value, string text)
		{
			_fuenteContextoDataAccess.displayMember = displayMember;
			_fuenteContextoDataAccess.valueMember = valueMember;
			return this._fuenteContextoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as FuenteContexto.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._fuenteContextoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="FuenteContexto"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="fuenteContexto">El objeto <see cref="FuenteContexto"/> a insertar.</param>
		public void Insert(FuenteContexto fuenteContexto)
		{
			this._fuenteContextoDataAccess.Insert(fuenteContexto);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="FuenteContexto"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="fuenteContexto">El objeto <see cref="FuenteContexto"/> a actualizar.</param>
		public void Update(FuenteContexto fuenteContexto)
		{
			int rowsAffected = this._fuenteContextoDataAccess.Update(fuenteContexto);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="FuenteContexto"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="FuenteContexto" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._fuenteContextoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}