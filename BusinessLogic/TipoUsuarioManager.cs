using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad TipoUsuario
	/// </summary>
	public class TipoUsuarioManager : BusinessLogicComponent
	{
		private TipoUsuarioDataAccess _tipoUsuarioDataAccess = new TipoUsuarioDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="TipoUsuario"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoUsuario" /></param>
		/// <returns>Un objeto <see cref="TipoUsuario"/>.</returns>
		public TipoUsuario Get(int id)
		{
			return this._tipoUsuarioDataAccess.Get(id);;
		}

        /// <summary>
        /// Retorna una lista con los tipo de usuario Siebel
        /// </summary>
        /// <returns></returns>
        public List<TipoUsuario> GetBySiebel()
        {
            int _idAntiguo = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["ANTIGUO"]);
            int _idMiembro = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["MIEMBRO"]);
            
            var _result = from tu in GetList()
                          where tu.Id.Equals(_idAntiguo) || tu.Id.Equals(_idMiembro)
                          select tu;

            return _result.Cast<TipoUsuario>().ToList();
        }

        /// <summary>
        /// Retorna todos los tipo de usuario Default
        /// </summary>
        /// <returns></returns>
        public List<TipoUsuario> GetAllIsDefault()
        {
            var _result = from tu in (new TipoUsuarioDataAccess()).GetList()
                          where tu.IsPrecioDefault = true
                          select tu;

            return _result.Cast<TipoUsuario>().ToList();
        }
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoUsuario> List()
		{
			return this._tipoUsuarioDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoUsuario.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<TipoUsuario> GetList()
		{
			return this._tipoUsuarioDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoUsuario.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoUsuario> GetList(string value, string text)
	        {
			return this._tipoUsuarioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoUsuario.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoUsuario> GetListWithAllItem()
	        {
			return this._tipoUsuarioDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoUsuario.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoUsuario> GetList(string valueMember, string displayMember, string value, string text)
		{
			_tipoUsuarioDataAccess.displayMember = displayMember;
			_tipoUsuarioDataAccess.valueMember = valueMember;
			return this._tipoUsuarioDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoUsuario.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._tipoUsuarioDataAccess.GetDataSet();
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoUsuario"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoUsuario">El objeto <see cref="TipoUsuario"/> a insertar.</param>
		public void Insert(TipoUsuario tipoUsuario)
		{
			this._tipoUsuarioDataAccess.Insert(tipoUsuario);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoUsuario"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoUsuario">El objeto <see cref="TipoUsuario"/> a actualizar.</param>
		public void Update(TipoUsuario tipoUsuario)
		{
			int rowsAffected = this._tipoUsuarioDataAccess.Update(tipoUsuario);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoUsuario"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoUsuario" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._tipoUsuarioDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}        
	}
}