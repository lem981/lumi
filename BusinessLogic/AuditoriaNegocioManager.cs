using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad AuditoriaNegocio
	/// </summary>
	public class AuditoriaNegocioManager : BusinessLogicComponent
	{
		private AuditoriaNegocioDataAccess _auditoriaNegocioDataAccess = new AuditoriaNegocioDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="AuditoriaNegocio"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="AuditoriaNegocio" /></param>
		/// <returns>Un objeto <see cref="AuditoriaNegocio"/>.</returns>
		public AuditoriaNegocio Get(int id)
		{
			return this._auditoriaNegocioDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as AuditoriaNegocio.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<AuditoriaNegocio> List()
		{
			return this._auditoriaNegocioDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<AuditoriaNegocio> GetList()
		{
			return this._auditoriaNegocioDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<AuditoriaNegocio> GetList(string value, string text)
	        {
			return this._auditoriaNegocioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<AuditoriaNegocio> GetListWithAllItem()
	        {
			return this._auditoriaNegocioDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<AuditoriaNegocio> GetList(string valueMember, string displayMember, string value, string text)
		{
			_auditoriaNegocioDataAccess.displayMember = displayMember;
			_auditoriaNegocioDataAccess.valueMember = valueMember;
			return this._auditoriaNegocioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as AuditoriaNegocio.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._auditoriaNegocioDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="AuditoriaNegocio"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="auditoriaNegocio">El objeto <see cref="AuditoriaNegocio"/> a insertar.</param>
		public void Insert(AuditoriaNegocio auditoriaNegocio)
		{
			this._auditoriaNegocioDataAccess.Insert(auditoriaNegocio);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="AuditoriaNegocio"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="auditoriaNegocio">El objeto <see cref="AuditoriaNegocio"/> a actualizar.</param>
		public void Update(AuditoriaNegocio auditoriaNegocio)
		{
			int rowsAffected = this._auditoriaNegocioDataAccess.Update(auditoriaNegocio);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="AuditoriaNegocio"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="AuditoriaNegocio" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._auditoriaNegocioDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}

        /// <summary>
        /// Retorno la cabecera de la auditoria
        /// </summary>
        /// <param name="objetoAuditoria"></param>
        /// <returns></returns>
        public DataSet GetAuditoriaCabecera(Enumeraciones.EnumObjetoAuditoria objetoAuditoria, int idMaterial, object fecha, string userName)
        {
            return (new AuditoriaNegocioDataAccess()).GetAuditoriaCabecera(objetoAuditoria.ToString(),idMaterial,fecha,userName);
        }

        public DataSet GetAuditoriaDatos(object idOrigen, object idDatosNegocio, object Fecha)
        {
            return (new AuditoriaNegocioDataAccess()).GetAuditoriaDatos(idOrigen, idDatosNegocio, Fecha);
        }
	}
}