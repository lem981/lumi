using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Pais
	/// </summary>
	public class PaisManejador : BusinessLogicComponent
	{
		private PaisAccesoDatos _accesoDatos = new PaisAccesoDatos();

        public const string DESC_VALID_OBLIGATORIO = "Descripción es un campo obligatorio.";
        public const string REGION_VALID_OBLIGATORIO = "Región es un campo obligatorio.";

        /// <summary>
		/// Retorna un objeto <see cref="Pais"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Pais" /></param>
		/// <returns>Un objeto <see cref="Pais"/>.</returns>
		public Pais Get(int id)
		{
			return this._accesoDatos.Get(id);;
		}

        public List<Pais> GetByRegion(object idregion)
        {
            if (idregion == null)
                return new List<Pais>();

            var _result = from P in this.GetList()
                          where P.IdRegion == int.Parse(idregion.ToString())
                          orderby P.Descripcion
                          select P;

            return _result.Cast<Pais>().ToList();
        }
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Pais.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Pais> List()
		{
			return this._accesoDatos.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Pais.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Pais> GetList()
		{
			return this._accesoDatos.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Pais.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Pais> GetList(string value, string text)
	        {
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Pais.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Pais> GetListWithAllItem()
	        {
			return this._accesoDatos.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Pais.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Pais> GetList(string valueMember, string displayMember, string value, string text)
		{
			_accesoDatos.displayMember = displayMember;
			_accesoDatos.valueMember = valueMember;
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Pais.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._accesoDatos.GetDataSet();
		}

        public DataTable GetDataTable(string descripcion, int? idRegion)
        {
            return _accesoDatos.GetDataTable(descripcion, idRegion);
        }

        /// <summary>
		/// Inserta un objeto <see cref="Pais"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="pais">El objeto <see cref="Pais"/> a insertar.</param>
        public void Grabar(Pais pais)
        {
            try
            {
                ValidarCampos(pais);
                if (pais.Id != 0)
                {
                    int rowsAffected = this._accesoDatos.Update(pais);
                    if (rowsAffected < 1)
                        throw new DBConcurrencyException();
                }
                else
                    this._accesoDatos.Insert(pais);
            }
            catch (Exception)
            {
                throw;
            }
        }

		/// <summary>
		/// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Pais" /></param>
		public void Eliminar(int id)
		{
			int rowsAffected = this._accesoDatos.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}

        void ValidarCampos(Pais pais)
        {
            if (pais.Descripcion.Trim() == string.Empty)
                throw new Exception(DESC_VALID_OBLIGATORIO);
            if (pais.IdRegion < 0)
                throw new Exception(REGION_VALID_OBLIGATORIO);
        }
    }
}