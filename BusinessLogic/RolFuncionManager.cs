using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad RolFuncion
	/// </summary>
	public class RolFuncionManager : BusinessLogicComponent
	{
		private RolFuncionDataAccess _accesoDatos = new RolFuncionDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="RolFuncion"/>, segun su primary key.
		/// </summary>
		/// <param name="iD">El atributo Id del objeto <see cref="RolFuncion" /></param>
		/// <returns>Un objeto <see cref="RolFuncion"/>.</returns>
		public RolFuncion Get(int iD)
		{
			return this._accesoDatos.Get(iD);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as RolFuncion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<RolFuncion> List()
		{
			return this._accesoDatos.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as RolFuncion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<RolFuncion> GetList()
		{
			return this._accesoDatos.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as RolFuncion.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<RolFuncion> GetList(string value, string text)
	        {
			return this._accesoDatos.GetList(value, text);
		}

        public List<RolFuncion> GetListByRolId(int rolId)
        {
            return (new DataAccess.RolFuncionDataAccess()).GetListByRolId(rolId);
        }

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as RolFuncion.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<RolFuncion> GetListWithAllItem()
	        {
			return this._accesoDatos.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as RolFuncion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<RolFuncion> GetList(string valueMember, string displayMember, string value, string text)
		{
			_accesoDatos.displayMember = displayMember;
			_accesoDatos.valueMember = valueMember;
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as RolFuncion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._accesoDatos.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="RolFuncion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="rolFuncion">El objeto <see cref="RolFuncion"/> a insertar.</param>
		public void Insert(RolFuncion rolFuncion)
		{
			this._accesoDatos.Insert(rolFuncion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="RolFuncion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="rolFuncion">El objeto <see cref="RolFuncion"/> a actualizar.</param>
		public void Update(RolFuncion rolFuncion)
		{
			int rowsAffected = this._accesoDatos.Update(rolFuncion);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="RolFuncion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="iD">El atributo Id del objeto <see cref="RolFuncion" /></param>
		public void Delete(int iD)
		{
			int rowsAffected = this._accesoDatos.Delete(iD);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}