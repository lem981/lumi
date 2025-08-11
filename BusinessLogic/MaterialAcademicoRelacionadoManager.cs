using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad MaterialAcademicoRelacionado
	/// </summary>
	public class MaterialAcademicoRelacionadoManager : BusinessLogicComponent
	{
		private MaterialAcademicoRelacionadoDataAccess _materialAcademicoRelacionadoDataAccess = new MaterialAcademicoRelacionadoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="MaterialAcademicoRelacionado"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="MaterialAcademicoRelacionado" /></param>
		/// <returns>Un objeto <see cref="MaterialAcademicoRelacionado"/>.</returns>
		public MaterialAcademicoRelacionado Get(int id)
		{
			return this._materialAcademicoRelacionadoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as MaterialAcademicoRelacionado.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<MaterialAcademicoRelacionado> List()
		{
			return this._materialAcademicoRelacionadoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoRelacionado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<MaterialAcademicoRelacionado> GetList()
		{
			return this._materialAcademicoRelacionadoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoRelacionado.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoRelacionado> GetList(string value, string text)
	        {
			return this._materialAcademicoRelacionadoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoRelacionado.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoRelacionado> GetListWithAllItem()
	        {
			return this._materialAcademicoRelacionadoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoRelacionado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoRelacionado> GetList(string valueMember, string displayMember, string value, string text)
		{
			_materialAcademicoRelacionadoDataAccess.displayMember = displayMember;
			_materialAcademicoRelacionadoDataAccess.valueMember = valueMember;
			return this._materialAcademicoRelacionadoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as MaterialAcademicoRelacionado.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._materialAcademicoRelacionadoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="MaterialAcademicoRelacionado"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoRelacionado">El objeto <see cref="MaterialAcademicoRelacionado"/> a insertar.</param>
		public void Insert(MaterialAcademicoRelacionado materialAcademicoRelacionado)
		{
			this._materialAcademicoRelacionadoDataAccess.Insert(materialAcademicoRelacionado);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="MaterialAcademicoRelacionado"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoRelacionado">El objeto <see cref="MaterialAcademicoRelacionado"/> a actualizar.</param>
		public void Update(MaterialAcademicoRelacionado materialAcademicoRelacionado)
		{
			int rowsAffected = this._materialAcademicoRelacionadoDataAccess.Update(materialAcademicoRelacionado);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="MaterialAcademicoRelacionado"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="MaterialAcademicoRelacionado" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._materialAcademicoRelacionadoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}