using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad MaterialAcademicoMencion
	/// </summary>
	public class MaterialAcademicoMencionManager : BusinessLogicComponent
	{
		private MaterialAcademicoMencionDataAccess _materialAcademicoMencionDataAccess = new MaterialAcademicoMencionDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="MaterialAcademicoMencion"/>, segun su primary key.
		/// </summary>
		/// <param name="idMaterialAcademico">El atributo IdMaterialAcademico del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idPersona">El atributo IdPersona del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idMencion">El atributo IdMencion del objeto <see cref="MaterialAcademicoMencion" /></param>
		/// <returns>Un objeto <see cref="MaterialAcademicoMencion"/>.</returns>
		public MaterialAcademicoMencion Get(int idMaterialAcademico,int idPersona,int idMencion)
		{
			return this._materialAcademicoMencionDataAccess.Get(idMaterialAcademico,idPersona,idMencion);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as MaterialAcademicoMencion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<MaterialAcademicoMencion> List()
		{
			return this._materialAcademicoMencionDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoMencion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<MaterialAcademicoMencion> GetList()
		{
			return this._materialAcademicoMencionDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoMencion.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoMencion> GetList(string value, string text)
	        {
			return this._materialAcademicoMencionDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoMencion.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoMencion> GetListWithAllItem()
	        {
			return this._materialAcademicoMencionDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoMencion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoMencion> GetList(string valueMember, string displayMember, string value, string text)
		{
			_materialAcademicoMencionDataAccess.displayMember = displayMember;
			_materialAcademicoMencionDataAccess.valueMember = valueMember;
			return this._materialAcademicoMencionDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as MaterialAcademicoMencion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._materialAcademicoMencionDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="MaterialAcademicoMencion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoMencion">El objeto <see cref="MaterialAcademicoMencion"/> a insertar.</param>
		public void Insert(MaterialAcademicoMencion materialAcademicoMencion)
		{
			this._materialAcademicoMencionDataAccess.Insert(materialAcademicoMencion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="MaterialAcademicoMencion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoMencion">El objeto <see cref="MaterialAcademicoMencion"/> a actualizar.</param>
		public void Update(MaterialAcademicoMencion materialAcademicoMencion)
		{
			int rowsAffected = this._materialAcademicoMencionDataAccess.Update(materialAcademicoMencion);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="MaterialAcademicoMencion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="idMaterialAcademico">El atributo IdMaterialAcademico del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idPersona">El atributo IdPersona del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idMencion">El atributo IdMencion del objeto <see cref="MaterialAcademicoMencion" /></param>
		public void Delete(int idMaterialAcademico,int idPersona,int idMencion)
		{
			int rowsAffected = this._materialAcademicoMencionDataAccess.Delete(idMaterialAcademico,idPersona,idMencion);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}