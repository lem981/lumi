using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad TipoMaterial
	/// </summary>
	public class TipoMaterialManager : BusinessLogicComponent
	{
		private TipoMaterialDataAccess _tipoMaterialDataAccess = new TipoMaterialDataAccess();
		
		/// <summary>
		/// Retorna un objeto <see cref="TipoMaterial"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoMaterial" /></param>
		/// <returns>Un objeto <see cref="TipoMaterial"/>.</returns>
		public TipoMaterial Get(int id)
		{
			return this._tipoMaterialDataAccess.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoMaterial.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoMaterial> List()
		{
			return this._tipoMaterialDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoMaterial.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<TipoMaterial> GetList()
		{
			return this._tipoMaterialDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoMaterial.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoMaterial> GetList(string value, string text)
	        {
			return this._tipoMaterialDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoMaterial.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoMaterial> GetListWithAllItem()
	        {
			return this._tipoMaterialDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoMaterial.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoMaterial> GetList(string valueMember, string displayMember, string value, string text)
		{
			_tipoMaterialDataAccess.displayMember = displayMember;
			_tipoMaterialDataAccess.valueMember = valueMember;
			return this._tipoMaterialDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoMaterial.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet(string texto)
		{
            return this._tipoMaterialDataAccess.GetDataSet(texto);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoMaterial"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoMaterial">El objeto <see cref="TipoMaterial"/> a insertar.</param>
		public void Insert(TipoMaterial tipoMaterial)
		{
			this._tipoMaterialDataAccess.Insert(tipoMaterial);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoMaterial"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoMaterial">El objeto <see cref="TipoMaterial"/> a actualizar.</param>
		public void Update(TipoMaterial tipoMaterial)
		{
			int rowsAffected = this._tipoMaterialDataAccess.Update(tipoMaterial);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoMaterial"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="TipoMaterial" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._tipoMaterialDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}

        /// <summary>
        /// Retorna si el tipo de mateiral cede derechos
        /// </summary>
        /// <param name="idTipoMaterial"></param>
        /// <returns></returns>
        public Enumeraciones.EmunAmbitosTipoMaterial CedeDerechos(object idTipoMaterial)
        {
            if (idTipoMaterial.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.VALOR_COMBOS_SIN_SELECCION)) || idTipoMaterial == null)
                return Enumeraciones.EmunAmbitosTipoMaterial.No;
                        
            return ((Lumini.BusinessLogic.Enumeraciones.EmunAmbitosTipoMaterial) Get(int.Parse(idTipoMaterial.ToString())).CedeDerechos);
            
        }

        /// <summary>
        /// Retorno si el tipo de material permite material provisorio
        /// </summary>
        /// <param name="idTipoMatarial"></param>
        /// <returns></returns>
        public bool isMaterialProvisorio(object idTipoMatarial)
        {
            if (idTipoMatarial.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.VALOR_COMBOS_SIN_SELECCION)))
                return false;

            return this.Get(int.Parse(idTipoMatarial.ToString())).MaterialProvisorio;
        }

        /// <summary>
        /// Retorna si el tipo de material requerie documento asignado
        /// </summary>
        /// <param name="idTipoMaterial"></param>
        /// <returns></returns>
        public bool RequerieDocumento(object idTipoMaterial)
        {
            if (idTipoMaterial == null || idTipoMaterial.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.VALOR_COMBOS_SIN_SELECCION)))
                return false;

            return Get(int.Parse(idTipoMaterial.ToString())).DocOblig;
        }
	}
}