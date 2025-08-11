using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Ciudad
	/// </summary>
	public class CiudadManejador : BusinessLogicComponent
	{
		private CiudadAccesoDatos _accesoDatos = new CiudadAccesoDatos();

        public const string DESC_VALID_OBLIGATORIO = "Descripción es un campo obligatorio.";
        public const string PAIS_VALID_OBLIGATORIO = "País es un campo obligatorio.";

		/// <summary>
		/// Retorna un objeto <see cref="Ciudad"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Ciudad" /></param>
		/// <returns>Un objeto <see cref="Ciudad"/>.</returns>
		public Ciudad Get(int id)
		{
			return this._accesoDatos.Get(id);;
		}

        /// <summary>
        /// Retorno las ciudades de un pais
        /// </summary>
        /// <param name="Idpais"></param>
        /// <returns></returns>
        public List<Ciudad> GetByPais(object Idpais)
        {
            /*if (Idpais == null || Idpais.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.VALOR_COMBOS_SIN_SELECCION)))
                return this.GetList();*/

            var _result = from c in this.GetList()
                          where c.IdPais == int.Parse(Idpais.ToString())
                          orderby c.Descripcion
                          select c;

            return _result.Cast<Ciudad>().ToList();
        }
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Ciudad.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Ciudad> List()
		{
			return this._accesoDatos.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Ciudad.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Ciudad> GetList()
		{
			return this._accesoDatos.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Ciudad.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Ciudad> GetList(string value, string text)
	        {
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Ciudad.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Ciudad> GetListWithAllItem()
	        {
			return this._accesoDatos.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Ciudad.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Ciudad> GetList(string valueMember, string displayMember, string value, string text)
		{
			_accesoDatos.displayMember = displayMember;
			_accesoDatos.valueMember = valueMember;
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Ciudad.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._accesoDatos.GetDataSet();
		}

        public DataTable GetDataTable()
        {
            return _accesoDatos.GetDataTable();
        }

        public DataTable GetDataTable(string descripcion, int? idPais)
        {
            return _accesoDatos.GetDataTable(descripcion, idPais);
        }

        /// <summary>
		/// Inserta un objeto <see cref="Ciudad"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="ciudad">El objeto <see cref="Ciudad"/> a insertar.</param>
        public void Grabar(Ciudad ciudad)
        {
            try
            {
                ValidarCampos(ciudad);
                if (ciudad.Id != 0)
                {
                    int rowsAffected = this._accesoDatos.Update(ciudad);
                    if (rowsAffected < 1)
                        throw new DBConcurrencyException();
                }
                else
                    this._accesoDatos.Insert(ciudad);
            }
            catch (Exception)
            {
                throw;
            }
        }

		/// <summary>
		/// Elimina un objeto <see cref="Ciudad"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Ciudad" /></param>
		public void Eliminar(int id)
		{
			int rowsAffected = this._accesoDatos.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}

        void ValidarCampos(Ciudad ciudad)
        {
            if (ciudad.Descripcion.Trim() == string.Empty)
                throw new Exception(DESC_VALID_OBLIGATORIO);
            if (ciudad.IdPais == 0)
                throw new Exception(PAIS_VALID_OBLIGATORIO);
        }
    }
}