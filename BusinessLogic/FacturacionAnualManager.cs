using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad FacturacionAnual
	/// </summary>
	public class FacturacionAnualManager : BusinessLogicComponent
	{
		private FacturacionAnualDataAccess _facturacionAnualDataAccess = new FacturacionAnualDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="FacturacionAnual"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="FacturacionAnual" /></param>
		/// <returns>Un objeto <see cref="FacturacionAnual"/>.</returns>
		public FacturacionAnual Get(int id)
		{
			return this._facturacionAnualDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as FacturacionAnual.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<FacturacionAnual> List()
		{
			return this._facturacionAnualDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FacturacionAnual.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<FacturacionAnual> GetList()
		{
			return this._facturacionAnualDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FacturacionAnual.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FacturacionAnual> GetList(string value, string text)
	        {
			return this._facturacionAnualDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FacturacionAnual.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FacturacionAnual> GetListWithAllItem()
	        {
			return this._facturacionAnualDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as FacturacionAnual.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<FacturacionAnual> GetList(string valueMember, string displayMember, string value, string text)
		{
			_facturacionAnualDataAccess.displayMember = displayMember;
			_facturacionAnualDataAccess.valueMember = valueMember;
			return this._facturacionAnualDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as FacturacionAnual.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._facturacionAnualDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="FacturacionAnual"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="facturacionAnual">El objeto <see cref="FacturacionAnual"/> a insertar.</param>
		public void Insert(FacturacionAnual facturacionAnual)
		{
			this._facturacionAnualDataAccess.Insert(facturacionAnual);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="FacturacionAnual"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="facturacionAnual">El objeto <see cref="FacturacionAnual"/> a actualizar.</param>
		public void Update(FacturacionAnual facturacionAnual)
		{
			int rowsAffected = this._facturacionAnualDataAccess.Update(facturacionAnual);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="FacturacionAnual"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="FacturacionAnual" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._facturacionAnualDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}