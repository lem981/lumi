using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Industria
	/// </summary>
	public class IndustriaManager : BusinessLogicComponent
	{
		private IndustriaDataAccess _industriaDataAccess = new IndustriaDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="Industria"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Industria" /></param>
		/// <returns>Un objeto <see cref="Industria"/>.</returns>
		public Industria Get(int id)
		{
			return this._industriaDataAccess.Get(id);;
		}

         /// <summary>
        /// Retorno las industrias de un sector
        /// </summary>
        /// <param name="sectorespecifico"></param>
        /// <returns></returns>
        public List<Industria> GetBySector(SectorEspecifico sectorespecifico)
        {
            if (sectorespecifico == null)
                return new List<Industria>();

            var _result = from I in this.GetList()
                          where I.IdSectorEspecifico == sectorespecifico.Id
                          orderby I.Descripcion
                          select I;

            return _result.Cast<Industria>().ToList();                          
        }
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Industria.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Industria> List()
		{
			return this._industriaDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Industria.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Industria> GetList()
		{
			return this._industriaDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Industria.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Industria> GetList(string value, string text)
	        {
			return this._industriaDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Industria.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Industria> GetListWithAllItem()
	        {
			return this._industriaDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Industria.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Industria> GetList(string valueMember, string displayMember, string value, string text)
		{
			_industriaDataAccess.displayMember = displayMember;
			_industriaDataAccess.valueMember = valueMember;
			return this._industriaDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Industria.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._industriaDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Industria"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="industria">El objeto <see cref="Industria"/> a insertar.</param>
		public void Insert(Industria industria)
		{
			this._industriaDataAccess.Insert(industria);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Industria"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="industria">El objeto <see cref="Industria"/> a actualizar.</param>
		public void Update(Industria industria)
		{
			int rowsAffected = this._industriaDataAccess.Update(industria);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Industria"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Industria" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._industriaDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}