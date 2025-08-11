using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{
    public class ModificacionBloqueManager
    {
        private ModificacionBloqueDataAccess _modificacionBloqueDataAccess = new ModificacionBloqueDataAccess();

        public List<ModificacionBloque> GetList(ModificacionBloque.TipoCambioEnum tipoCambio)
        {
            return this._modificacionBloqueDataAccess.GetList(tipoCambio);
        }

        public List<ModificacionBloque> GetList(ModificacionBloque.TipoCambioEnum tipoCambio, Bloque bloque)
        {
            return this._modificacionBloqueDataAccess.GetList(tipoCambio, bloque);
        }

        public List<ModificacionBloque> GetList(Bloque bloque)
        {
            return this._modificacionBloqueDataAccess.GetList(bloque);
        }

        public List<ModificacionBloque> GetList(BloqueFrontEnd bloque)
        {
            return this._modificacionBloqueDataAccess.GetList(bloque);
        }

        public void InsertOrUpdate(ModificacionBloque modificacionBloque)
        {
            if (modificacionBloque.IdCambio != -1)
            {
                if (modificacionBloque.Modified)
                    this._modificacionBloqueDataAccess.Update(modificacionBloque);
            }
            else
            {
                int id = this._modificacionBloqueDataAccess.Insert(modificacionBloque);
                new ReflectionManager().setIdInAllElements(modificacionBloque, "IdCambio", id);
            }
            modificacionBloque.SetUnModified();
        }
    }
}
