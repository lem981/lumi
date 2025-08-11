using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class MaterialCambioManager
    {

        private MaterialCambioDataAccess _materialCambioDataAccess = new MaterialCambioDataAccess();
        /// <summary>
        ///  Inserta los materiales que que fueron agregados o eliminados , ya sea por gestion de cambio o no. Utlizado a  modo de log
        /// </summary>
        /// <param name="envio"></param>
        public void Insert(Envio envio)
        {
            foreach( var bloque in envio.Bloques)
                foreach( var actividad in bloque.Actividades)
                    foreach (var material in actividad.Materiales)
                        if (material.EnAgregacion || material.EnEliminacion || material.EnModificacionAtributo)
                        {
                            _materialCambioDataAccess.Insert(material);
                        }
        }

        public List<MaterialCambio> GetList(int gestionDeCambioId)
        {
            return this._materialCambioDataAccess.GetList(gestionDeCambioId);
        }
    }
}
