using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;
using System.Data;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class EstadoDRMManager
    {
        private EstadoDRMDataAccess _estadoDataAccess = new EstadoDRMDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="Estado"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Estado" /></param>
        /// <returns>Un objeto <see cref="Estado"/>.</returns>
        public EstadoDRM Get(int Id)
        {
            return this._estadoDataAccess.Get(Id);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Estado"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="estado">El objeto <see cref="Estado"/> a actualizar.</param>
        public void Update(EstadoDRM estado)
        {
            int rowsAffected = this._estadoDataAccess.Update(estado);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Elimina un objeto <see cref="EstadoPedido"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="EstadoPedido" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._estadoDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }


        public List<EstadoDRM> GetEstados(DateTime? FechaDesde)
        {
            return _estadoDataAccess.GetEstados(FechaDesde);
        }

    }
}
