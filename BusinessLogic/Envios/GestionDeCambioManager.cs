using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using System.Data;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class GestionDeCambioManager
    {
        private GestionDeCambioDataAccess _gestionDeCambioDataAccess = new GestionDeCambioDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="GestionDeCambio"/>, segun sugestionDeCambio
        /// </summary>
        /// <param name="gestionDeCambio">El objeto gestionDeCambio <see cref="GestionDeCambio" /></param>
        /// <returns>Un objeto <see cref="GestionDeCambio"/>.</returns>
        public GestionDeCambio Get(GestionDeCambio gestionDeCambio)
        {
            return _gestionDeCambioDataAccess.Get(gestionDeCambio);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bloque">bloque al que pertenecen las gestionDeCambioes</param>
        /// <returns></returns>
        public List<GestionDeCambio> GetList(int idEnvio)
        {
            return this._gestionDeCambioDataAccess.GetList(idEnvio);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="GestionDeCambio"/> en la base de datos.
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="gestionDeCambio">El objeto <see cref="GestionDeCambio"/> a actualizar.</param>
        public void Insert(GestionDeCambio gestionDeCambio)
        {
            int id = this._gestionDeCambioDataAccess.Insert(gestionDeCambio);
            new ReflectionManager().setId(gestionDeCambio, "IdGestionDeCambio", id);
        }

        /// <summary>
        /// Elimina un objeto <see cref="GestionDeCambioPedido"/> de la base de datos segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto</param>
        public void Delete(int id,int idEnvio)
        {
            int rowsAffected = this._gestionDeCambioDataAccess.Delete(id,idEnvio);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }
    }
}
