using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad TipoDocumento
	/// </summary>
	public class TipoDocumentoManager : BusinessLogicComponent
	{
		private TipoDocumentoDataAccess _tipoDocumentoDataAccess = new TipoDocumentoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="TipoDocumento"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoDocumento" /></param>
		/// <returns>Un objeto <see cref="TipoDocumento"/>.</returns>
		public TipoDocumento Get(int id)
		{
			return this._tipoDocumentoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoDocumento.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoDocumento> List()
		{
			return this._tipoDocumentoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoDocumento.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<TipoDocumento> GetList()
		{
			return this._tipoDocumentoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoDocumento.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoDocumento> GetList(string value, string text)
	        {
			return this._tipoDocumentoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoDocumento.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoDocumento> GetListWithAllItem()
	        {
			return this._tipoDocumentoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoDocumento.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoDocumento> GetList(string valueMember, string displayMember, string value, string text)
		{
			_tipoDocumentoDataAccess.displayMember = displayMember;
			_tipoDocumentoDataAccess.valueMember = valueMember;
			return this._tipoDocumentoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoDocumento.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._tipoDocumentoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoDocumento"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoDocumento">El objeto <see cref="TipoDocumento"/> a insertar.</param>
		public void Insert(TipoDocumento tipoDocumento)
		{
			this._tipoDocumentoDataAccess.Insert(tipoDocumento);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoDocumento"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoDocumento">El objeto <see cref="TipoDocumento"/> a actualizar.</param>
		public void Update(TipoDocumento tipoDocumento)
		{
			int rowsAffected = this._tipoDocumentoDataAccess.Update(tipoDocumento);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoDocumento"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoDocumento" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._tipoDocumentoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}