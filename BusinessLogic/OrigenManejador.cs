using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Origen
	/// </summary>
	public class OrigenManejador : BusinessLogicComponent
	{
		private OrigenDataAccess _accesoDatos = new OrigenDataAccess();

        public const string DESC_VALID_OBLIGATORIO = "Descripción es un campo obligatorio.";
        public const string DESC_CORTA_VALID_OBLIGATORIO = "Descripción corta es un campo obligatorio.";
		
		/// <summary>
		/// Retorna un objeto <see cref="Origen"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Origen" /></param>
		/// <returns>Un objeto <see cref="Origen"/>.</returns>
		public Origen Get(int id)
		{
			return this._accesoDatos.Get(id);;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Origen.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Origen> List()
		{
			return this._accesoDatos.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Origen.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	        public List<Origen> GetList()
		{
			return this._accesoDatos.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Origen.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Origen> GetList(string value, string text)
	        {
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Origen.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Origen> GetListWithAllItem()
	        {
			return this._accesoDatos.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Origen.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Origen> GetList(string valueMember, string displayMember, string value, string text)
		{
			_accesoDatos.displayMember = displayMember;
			_accesoDatos.valueMember = valueMember;
			return this._accesoDatos.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Origen.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			return this._accesoDatos.GetDataSet();
		}

        public DataTable GetDataTable(string nombre)
        {
            return _accesoDatos.GetDataTable(nombre);
        }

        /// <summary>
		/// Inserta un objeto <see cref="Origen"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="origen">El objeto <see cref="Origen"/> a insertar.</param>
		public void Grabar(Origen origen)
		{
            try
            {
                ValidarCampos(origen);
                if (origen.Id != 0)
                {
                    int rowsAffected = this._accesoDatos.Update(origen);
                    if (rowsAffected < 1)
                        throw new DBConcurrencyException();
                }
                else
                    this._accesoDatos.Insert(origen);
            }
            catch (Exception)
            {
                throw;
            }
        }
		
		/// <summary>
		/// Elimina un objeto <see cref="Origen"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Origen" /></param>
        public void Eliminar(int id)
		{
			int rowsAffected = this._accesoDatos.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}

        /// <summary>
        /// Valida si el id corresponde al origen IAE
        /// </summary>
        /// <param name="idOrigen"></param>
        /// <returns></returns>
        public bool IsOrigenIAE(int idOrigen)
        {
            return (idOrigen.ToString() == WebConfigEntity.GetValueByKay(KEYs.ID_ORIGEN_IAE));
        }

        void ValidarCampos(Origen origen)
        {
            if (origen.Descripcion.Trim() == string.Empty)
                throw new Exception(DESC_VALID_OBLIGATORIO);
            if (origen.DescripcionCorta.Trim() == string.Empty)
                throw new Exception(DESC_CORTA_VALID_OBLIGATORIO);
        }

        

    }
}