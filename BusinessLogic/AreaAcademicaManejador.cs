using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Logica de negocio para la entidad AreaAcademica
    /// </summary>
    public class AreaAcademicaManejador : BusinessLogicComponent
    {
        private AreaAcademicaAccesoDatos _accesoDatos = new AreaAcademicaAccesoDatos();

        public const string DESC_CORTA_VALID_OBLIGATORIO = "Descripción corta es un campo obligatorio.";
        public const string DESC_INTERNA_VALID_OBLIGATORIO = "Descripción interna es un campo obligatorio.";
        public const string DESC_EXTERNA_VALID_OBLIGATORIO = "Descripción externa es un campo obligatorio.";

        /// <summary>
        /// Retorna un objeto <see cref="AreaAcademica"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="AreaAcademica" /></param>
        /// <returns>Un objeto <see cref="AreaAcademica"/>.</returns>
        public AreaAcademica Get(int id)
        {
            return this._accesoDatos.Get(id); ;
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<AreaAcademica> List()
        {
            return this._accesoDatos.List();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<AreaAcademica> GetList()
        {
            return this._accesoDatos.GetList();
        }

        public DataTable GetDataTable(string descripcion)
        {
            return _accesoDatos.GetDataTable(descripcion);
        }

        public DataTable GetDataTable()
        {
            return _accesoDatos.GetDataTable();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AreaAcademica.
        /// insertando en la coleccion el objeto pasado por parametro
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<AreaAcademica> GetList(string value, string text)
        {
            return this._accesoDatos.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AreaAcademica.
        /// insertando en la coleccion el objeto que represeanta el item todos seleccionados
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<AreaAcademica> GetListWithAllItem()
        {
            return this._accesoDatos.GetList("-1", "<Todos>");
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<AreaAcademica> GetList(string valueMember, string displayMember, string value, string text)
        {
            _accesoDatos.displayMember = displayMember;
            _accesoDatos.valueMember = valueMember;
            return this._accesoDatos.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as AreaAcademica.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            return this._accesoDatos.GetDataSet();
        }

        /// <summary>
        /// Inserta un objeto <see cref="AreaAcademica"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="areaAcademica">El objeto <see cref="AreaAcademica"/> a insertar.</param>
        /// 
        public void Grabar(AreaAcademica areaAcademica)
        {
            try{
                ValidarCampos(areaAcademica);
                if (areaAcademica.Id != 0)
                {
                    int rowsAffected = this._accesoDatos.Update(areaAcademica);
                    if (rowsAffected < 1)
                        throw new DBConcurrencyException();
                }
                else
                    this._accesoDatos.Insert(areaAcademica);
            }
            catch (Exception) {
                throw;
            }
        }

        /// <summary>
        /// Elimina un objeto <see cref="AreaAcademica"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="AreaAcademica" /></param>
        public void Eliminar(int id)
        {
            int rowsAffected = this._accesoDatos.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        void ValidarCampos(AreaAcademica areaAcademica)
        {
            if (areaAcademica.DescripcionCorta.Trim() == string.Empty)
                throw new Exception(DESC_CORTA_VALID_OBLIGATORIO);
            if (areaAcademica.DescripcionInterna.Trim() == string.Empty)
                throw new Exception(DESC_INTERNA_VALID_OBLIGATORIO);
            if (areaAcademica.DescripcionExterna.Trim() == string.Empty)
                throw new Exception(DESC_EXTERNA_VALID_OBLIGATORIO);
        }

    }
}