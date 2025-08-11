using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Region
	/// </summary>
	public class RegionManejador : BusinessLogicComponent
	{
		private RegionAccesoDatos _accesoDatos = new RegionAccesoDatos();

        public const string DESC_VALID_OBLIGATORIO = "Descripción es un campo obligatorio.";
        
        /// <summary>
		/// Retorna un objeto <see cref="Region"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Region" /></param>
		/// <returns>Un objeto <see cref="Region"/>.</returns>
		public Region Get(int id)
		{
			return this._accesoDatos.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Region.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Region> List()
		{
			return this._accesoDatos.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Region.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Region> GetList()
		{
			return this._accesoDatos.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Region.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Region> GetList(string value, string text)
	        {
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Region.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Region> GetListWithAllItem()
	        {
			return this._accesoDatos.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Region.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Region> GetList(string valueMember, string displayMember, string value, string text)
		{
			_accesoDatos.displayMember = displayMember;
			_accesoDatos.valueMember = valueMember;
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Region.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._accesoDatos.GetDataSet();
		}

        public DataTable GetDataTable(string descripcion)
        {
            return _accesoDatos.GetDataTable(descripcion);
        }

        /// <summary>
		/// Inserta un objeto <see cref="Region"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="region">El objeto <see cref="Region"/> a insertar.</param>
        public void Grabar(Region region)
        {
            try
            {
                ValidarCampos(region);
                if (region.Id != 0)
                {
                    int rowsAffected = this._accesoDatos.Update(region);
                    if (rowsAffected < 1)
                        throw new DBConcurrencyException();
                }
                else
                    this._accesoDatos.Insert(region);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Insert(Region region)
		{
			this._accesoDatos.Insert(region);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Region"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="region">El objeto <see cref="Region"/> a actualizar.</param>
		public void Update(Region region)
		{
			int rowsAffected = this._accesoDatos.Update(region);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Region"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Region" /></param>
		public void Eliminar(int id)
		{
			int rowsAffected = this._accesoDatos.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}

        void ValidarCampos(Region region)
        {
            if (region.Descripcion.Trim() == string.Empty)
                throw new Exception(DESC_VALID_OBLIGATORIO);
        }
    
    }
}