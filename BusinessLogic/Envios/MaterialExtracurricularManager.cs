using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Data;


namespace Lumini.BusinessLogic.Envios
{
    public class MaterialExtracurricularManager
    {

        private MaterialExtracurricularDataAccess _materialExtracurricularDataAccess = new MaterialExtracurricularDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="MaterialExtracurricular"/>, segun su primary key.
        /// </summary>
        /// <param name="EnvioId">El atributo EnvioId del objeto</param>
        /// <returns>Un objeto <see cref="MaterialExtracurricular"/>.</returns>
        public MaterialExtracurricular Get(int EnvioId)
        {
            return this._materialExtracurricularDataAccess.Get(EnvioId);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialExtracurricular.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialExtracurricular> GetList(int EnvioId)
        {
            return this._materialExtracurricularDataAccess.GetList(EnvioId);
        }

        public void InsertOrUpdate(MaterialExtracurricular materialExtracurricular)
        {
            if (materialExtracurricular == null)
                return;

            if (! materialExtracurricular.esEnvioNuevo)
            {
                if (materialExtracurricular.Modified)
                    this._materialExtracurricularDataAccess.Update(materialExtracurricular);
            }
            else
            {
                this._materialExtracurricularDataAccess.Insert(materialExtracurricular);
                materialExtracurricular.esEnvioNuevo = false;
            }
            materialExtracurricular.SetUnModified();
        }

        /// <summary>
        /// Elimina un objeto <see cref="MaterialExtracurricularPedido"/> de la base de datos segun su primary key.
        /// <seealso cref="InsertOrUpdate"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="id" /></param>
        public void Delete(MaterialExtracurricular materialExtracurricular)
        {
            int rowsAffected = this._materialExtracurricularDataAccess.Delete(materialExtracurricular);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }
    }
}
