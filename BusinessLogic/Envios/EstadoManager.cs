using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{
    public class EstadoManager
    {
        private EstadoDataAccess _estadoDataAccess = new EstadoDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="Estado"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Estado" /></param>
        /// <returns>Un objeto <see cref="Estado"/>.</returns>
        public Estado Get(int Id)
        {
            return this._estadoDataAccess.Get(Id);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Estado"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="estado">El objeto <see cref="Estado"/> a actualizar.</param>
        public void Update(Estado estado)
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


        public List<Estado> GetEstados(int IdLineaPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, DateTime? FechaDesde)
        {
            return _estadoDataAccess.GetEstados(IdLineaPrograma, idPrograma, IdEdicion, IdModulo, IdMateria, FechaDesde);
        }

    }
}
