using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad CantidadEmpleados
	/// </summary>
	public class CantidadEmpleadosManager : BusinessLogicComponent
	{
		private CantidadEmpleadosDataAccess _cantidadEmpleadosDataAccess = new CantidadEmpleadosDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="CantidadEmpleados"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="CantidadEmpleados" /></param>
		/// <returns>Un objeto <see cref="CantidadEmpleados"/>.</returns>
		public CantidadEmpleados Get(int id)
		{
			return this._cantidadEmpleadosDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as CantidadEmpleados.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<CantidadEmpleados> List()
		{
			return this._cantidadEmpleadosDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as CantidadEmpleados.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<CantidadEmpleados> GetList()
		{
			return this._cantidadEmpleadosDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as CantidadEmpleados.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<CantidadEmpleados> GetList(string value, string text)
	        {
			return this._cantidadEmpleadosDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as CantidadEmpleados.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<CantidadEmpleados> GetListWithAllItem()
	        {
			return this._cantidadEmpleadosDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as CantidadEmpleados.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<CantidadEmpleados> GetList(string valueMember, string displayMember, string value, string text)
		{
			_cantidadEmpleadosDataAccess.displayMember = displayMember;
			_cantidadEmpleadosDataAccess.valueMember = valueMember;
			return this._cantidadEmpleadosDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as CantidadEmpleados.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._cantidadEmpleadosDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="CantidadEmpleados"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="cantidadEmpleados">El objeto <see cref="CantidadEmpleados"/> a insertar.</param>
		public void Insert(CantidadEmpleados cantidadEmpleados)
		{
			this._cantidadEmpleadosDataAccess.Insert(cantidadEmpleados);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="CantidadEmpleados"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="cantidadEmpleados">El objeto <see cref="CantidadEmpleados"/> a actualizar.</param>
		public void Update(CantidadEmpleados cantidadEmpleados)
		{
			int rowsAffected = this._cantidadEmpleadosDataAccess.Update(cantidadEmpleados);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="CantidadEmpleados"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="CantidadEmpleados" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._cantidadEmpleadosDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}