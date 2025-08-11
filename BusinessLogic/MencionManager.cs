using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Mencion
	/// </summary>
	public class MencionManager : BusinessLogicComponent
	{
		private MencionDataAccess _mencionDataAccess = new MencionDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="Mencion"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Mencion" /></param>
		/// <returns>Un objeto <see cref="Mencion"/>.</returns>
		public Mencion Get(int id)
		{
			return this._mencionDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Mencion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Mencion> List()
		{
			return this._mencionDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Mencion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Mencion> GetList()
		{
			return this._mencionDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Mencion.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Mencion> GetList(string value, string text)
	        {
			return this._mencionDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Mencion.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Mencion> GetListWithAllItem()
	        {
			return this._mencionDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Mencion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Mencion> GetList(string valueMember, string displayMember, string value, string text)
		{
			_mencionDataAccess.displayMember = displayMember;
			_mencionDataAccess.valueMember = valueMember;
			return this._mencionDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Mencion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._mencionDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Mencion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="mencion">El objeto <see cref="Mencion"/> a insertar.</param>
		public void Insert(Mencion mencion)
		{
			this._mencionDataAccess.Insert(mencion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Mencion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="mencion">El objeto <see cref="Mencion"/> a actualizar.</param>
		public void Update(Mencion mencion)
		{
			int rowsAffected = this._mencionDataAccess.Update(mencion);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Mencion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Mencion" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._mencionDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}

        /// <summary>
        /// Retorno si la mencion requiere firma de contrato
        /// </summary>
        /// <param name="idMencion"></param>
        /// <returns></returns>
        public bool FirmaContrato(object idMencion)
        {
            if (idMencion == null || int.Parse(idMencion.ToString()) < 1)
                return false;

            return Get(int.Parse(idMencion.ToString())).FirmaContrato;
        }
	}
}