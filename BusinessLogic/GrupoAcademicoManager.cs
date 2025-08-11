using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad GrupoAcademico
	/// </summary>
	public class GrupoAcademicoManager : BusinessLogicComponent
	{
		private GrupoAcademicoDataAccess _grupoAcademicoDataAccess = new GrupoAcademicoDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="GrupoAcademico"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="GrupoAcademico" /></param>
		/// <returns>Un objeto <see cref="GrupoAcademico"/>.</returns>
		public GrupoAcademico Get(int id)
		{
			return this._grupoAcademicoDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as GrupoAcademico.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<GrupoAcademico> List()
		{
			return this._grupoAcademicoDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as GrupoAcademico.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<GrupoAcademico> GetList()
		{
			return this._grupoAcademicoDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as GrupoAcademico.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<GrupoAcademico> GetList(string value, string text)
	        {
			return this._grupoAcademicoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as GrupoAcademico.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<GrupoAcademico> GetListWithAllItem()
	        {
			return this._grupoAcademicoDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as GrupoAcademico.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<GrupoAcademico> GetList(string valueMember, string displayMember, string value, string text)
		{
			_grupoAcademicoDataAccess.displayMember = displayMember;
			_grupoAcademicoDataAccess.valueMember = valueMember;
			return this._grupoAcademicoDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as GrupoAcademico.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._grupoAcademicoDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="GrupoAcademico"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="grupoAcademico">El objeto <see cref="GrupoAcademico"/> a insertar.</param>
		public void Insert(GrupoAcademico grupoAcademico)
		{
			this._grupoAcademicoDataAccess.Insert(grupoAcademico);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="GrupoAcademico"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="grupoAcademico">El objeto <see cref="GrupoAcademico"/> a actualizar.</param>
		public void Update(GrupoAcademico grupoAcademico)
		{
			int rowsAffected = this._grupoAcademicoDataAccess.Update(grupoAcademico);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="GrupoAcademico"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="GrupoAcademico" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._grupoAcademicoDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}