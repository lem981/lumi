using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad TipoTituloAplicacion
	/// </summary>
	public class TipoTituloAplicacionManager : BusinessLogicComponent
	{
		private TipoTituloAplicacionDataAccess _tipoTituloAplicacionDataAccess = new TipoTituloAplicacionDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="TipoTituloAplicacion"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoTituloAplicacion" /></param>
		/// <returns>Un objeto <see cref="TipoTituloAplicacion"/>.</returns>
		public TipoTituloAplicacion Get(int id)
		{
			return this._tipoTituloAplicacionDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoTituloAplicacion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoTituloAplicacion> List()
		{
			return this._tipoTituloAplicacionDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoTituloAplicacion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<TipoTituloAplicacion> GetList()
		{
			return this._tipoTituloAplicacionDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoTituloAplicacion.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoTituloAplicacion> GetList(string value, string text)
	        {
			return this._tipoTituloAplicacionDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoTituloAplicacion.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoTituloAplicacion> GetListWithAllItem()
	        {
			return this._tipoTituloAplicacionDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoTituloAplicacion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoTituloAplicacion> GetList(string valueMember, string displayMember, string value, string text)
		{
			_tipoTituloAplicacionDataAccess.displayMember = displayMember;
			_tipoTituloAplicacionDataAccess.valueMember = valueMember;
			return this._tipoTituloAplicacionDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoTituloAplicacion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._tipoTituloAplicacionDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoTituloAplicacion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoTituloAplicacion">El objeto <see cref="TipoTituloAplicacion"/> a insertar.</param>
		public void Insert(TipoTituloAplicacion tipoTituloAplicacion)
		{
			this._tipoTituloAplicacionDataAccess.Insert(tipoTituloAplicacion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoTituloAplicacion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoTituloAplicacion">El objeto <see cref="TipoTituloAplicacion"/> a actualizar.</param>
		public void Update(TipoTituloAplicacion tipoTituloAplicacion)
		{
			int rowsAffected = this._tipoTituloAplicacionDataAccess.Update(tipoTituloAplicacion);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoTituloAplicacion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoTituloAplicacion" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._tipoTituloAplicacionDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}