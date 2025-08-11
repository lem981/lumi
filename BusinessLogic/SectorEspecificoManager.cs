using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad SectorEspecifico
	/// </summary>
	public class SectorEspecificoManager : BusinessLogicComponent
	{
		private SectorEspecificoDataAccess _sectorEspecificoDataAccess = new SectorEspecificoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="SectorEspecifico"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="SectorEspecifico" /></param>
		/// <returns>Un objeto <see cref="SectorEspecifico"/>.</returns>
		public SectorEspecifico Get(int id)
		{
			return this._sectorEspecificoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as SectorEspecifico.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<SectorEspecifico> List()
		{
			return this._sectorEspecificoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as SectorEspecifico.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<SectorEspecifico> GetList()
		{
			return this._sectorEspecificoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as SectorEspecifico.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<SectorEspecifico> GetList(string value, string text)
	        {
			return this._sectorEspecificoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as SectorEspecifico.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<SectorEspecifico> GetListWithAllItem()
	        {
			return this._sectorEspecificoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as SectorEspecifico.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<SectorEspecifico> GetList(string valueMember, string displayMember, string value, string text)
		{
			_sectorEspecificoDataAccess.displayMember = displayMember;
			_sectorEspecificoDataAccess.valueMember = valueMember;
			return this._sectorEspecificoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as SectorEspecifico.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._sectorEspecificoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="SectorEspecifico"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="sectorEspecifico">El objeto <see cref="SectorEspecifico"/> a insertar.</param>
		public void Insert(SectorEspecifico sectorEspecifico)
		{
			this._sectorEspecificoDataAccess.Insert(sectorEspecifico);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="SectorEspecifico"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="sectorEspecifico">El objeto <see cref="SectorEspecifico"/> a actualizar.</param>
		public void Update(SectorEspecifico sectorEspecifico)
		{
			int rowsAffected = this._sectorEspecificoDataAccess.Update(sectorEspecifico);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="SectorEspecifico"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="SectorEspecifico" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._sectorEspecificoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}