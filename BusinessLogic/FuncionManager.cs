using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Funcion
	/// </summary>
	public class FuncionManager : BusinessLogicComponent
	{
		private FuncionDataAccess _accesoDatos = new FuncionDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="Funcion"/>, segun su primary key.
		/// </summary>
		/// <param name="iD">El atributo Id del objeto <see cref="Funcion" /></param>
		/// <returns>Un objeto <see cref="Funcion"/>.</returns>
		public Funcion Get(int iD)
		{
			return this._accesoDatos.Get(iD);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Funcion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Funcion> List()
		{
			return this._accesoDatos.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Funcion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	    public List<Funcion> GetList()
		{
			return this._accesoDatos.GetList();
		}

        public List<Funcion> GetListByRolFuncion(string funcionReferencia, string userGroup)
        {
            return (new DataAccess.FuncionDataAccess()).GetListByRol_Funcion(funcionReferencia,userGroup);
        }


        public DataTable GetDtFuncionByRol(int rolId)
        {
            return (new DataAccess.FuncionDataAccess()).FuncionGetByRol(rolId);
        }

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Funcion.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Funcion> GetList(string value, string text)
	        {
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Funcion.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Funcion> GetListWithAllItem()
	        {
			return this._accesoDatos.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Funcion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Funcion> GetList(string valueMember, string displayMember, string value, string text)
		{
			_accesoDatos.displayMember = displayMember;
			_accesoDatos.valueMember = valueMember;
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Funcion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._accesoDatos.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Funcion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="funcion">El objeto <see cref="Funcion"/> a insertar.</param>
		public void Insert(Funcion funcion)
		{
			this._accesoDatos.Insert(funcion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Funcion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="funcion">El objeto <see cref="Funcion"/> a actualizar.</param>
		public void Update(Funcion funcion)
		{
			int rowsAffected = this._accesoDatos.Update(funcion);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Funcion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="iD">El atributo Id del objeto <see cref="Funcion" /></param>
		public void Delete(int iD)
		{
			int rowsAffected = this._accesoDatos.Delete(iD);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}