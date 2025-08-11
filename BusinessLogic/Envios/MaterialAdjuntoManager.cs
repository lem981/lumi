using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{
    public class MaterialAdjuntoManager
    {
        private MaterialAdjuntoDataAccess _materialAdjuntoDataAccess = new MaterialAdjuntoDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="MaterialAdjunto"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialAdjunto" /></param>
        /// <returns>Un objeto <see cref="MaterialAdjunto"/>.</returns>
        public Material Get(Material materialAdjunto)
        {
            return _materialAdjuntoDataAccess.Get(materialAdjunto);
        }

        public List<Material> GetList(Actividad actividad)
        {
            return _materialAdjuntoDataAccess.GetList(actividad);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="MaterialAdjunto"/> en la base de datos.
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialAdjunto">El objeto <see cref="MaterialAdjunto"/> a actualizar.</param>
        public void InsertOrUpdate(Material materialAdjunto)
        {
            if (materialAdjunto.IdMaterial != -1)
            {
                if (materialAdjunto.Modified)
                    this._materialAdjuntoDataAccess.Update(materialAdjunto);
            }
            else
            {
                int id = this._materialAdjuntoDataAccess.Insert(materialAdjunto);
                new ReflectionManager().setId(materialAdjunto, "IdMaterial", id);
            }
            materialAdjunto.SetUnModified();
        }

        public void Delete(int id)
        {
            int rowsAffected = this._materialAdjuntoDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }


    }
}
