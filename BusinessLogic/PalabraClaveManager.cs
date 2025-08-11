using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad PalabraClave
	/// </summary>
	public class PalabraClaveManager : BusinessLogicComponent
	{
		private PalabraClaveDataAccess _palabraClaveDataAccess = new PalabraClaveDataAccess();
        
		
		/// <summary>
		/// Retorna un objeto <see cref="PalabraClave"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="PalabraClave" /></param>
		/// <returns>Un objeto <see cref="PalabraClave"/>.</returns>
		public PalabraClave Get(int id)
		{
			return this._palabraClaveDataAccess.Get(id);;
		}

        /// <summary>
        /// Retorna un objeto <see cref="PalabraClave"/>, segun su descripcion.
        /// </summary>
        /// <param name="descripcion">El atributo Descripcion del objeto <see cref="PalabraClave"/></param>
        /// <returns>Un objeto <see cref="PalabraClave"/>.</returns>
        public PalabraClave Get(string descripcion)
        {
            return this._palabraClaveDataAccess.Get(descripcion); ;
        }

		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PalabraClave.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<PalabraClave> List()
		{
			return this._palabraClaveDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PalabraClave.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<PalabraClave> GetList()
		{
			return this._palabraClaveDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PalabraClave.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PalabraClave> GetList(string value, string text)
	        {
			return this._palabraClaveDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PalabraClave.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PalabraClave> GetListWithAllItem()
	        {
			return this._palabraClaveDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PalabraClave.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PalabraClave> GetList(string valueMember, string displayMember, string value, string text)
		{
			_palabraClaveDataAccess.displayMember = displayMember;
			_palabraClaveDataAccess.valueMember = valueMember;
			return this._palabraClaveDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as PalabraClave.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._palabraClaveDataAccess.GetDataSet();
		}

        public DataTable GetDataTable(string descripcion)
        {
            //return _accesoDatos.GetDataTable(descripcion);
            return _palabraClaveDataAccess.GetDataTable(descripcion);
            
        }

        public void Grabar(PalabraClave palabraclave)
        {
            try
            {
                //ValidarCampos(palabraclave);
                if (palabraclave.Id != 0)
                {
                    // int rowsAffected = this._accesoDatos.Update(palabraclave);
                    int rowsAffected = this._palabraClaveDataAccess.Update(palabraclave);
                    if (rowsAffected < 1)
                        throw new DBConcurrencyException();
                }
                else
                    //this._accesoDatos.Insert(palabraclave);
                    this._palabraClaveDataAccess.Insert(palabraclave);
            }
            catch (Exception)
            {
                throw;
            }
        }

		/// <summary>
		/// Inserta un objeto <see cref="PalabraClave"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="palabraClave">El objeto <see cref="PalabraClave"/> a insertar.</param>
		public void Insert(PalabraClave palabraClave)
		{
			this._palabraClaveDataAccess.Insert(palabraClave);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="PalabraClave"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="palabraClave">El objeto <see cref="PalabraClave"/> a actualizar.</param>
		public void Update(PalabraClave palabraClave)
		{
			int rowsAffected = this._palabraClaveDataAccess.Update(palabraClave);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="PalabraClave"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="PalabraClave" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._palabraClaveDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
	}
}