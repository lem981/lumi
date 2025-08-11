using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class ActividadFrontEndManager
    {
        private ActividadFrontEndDataAccess _actividadFrontEndDataAccess = new ActividadFrontEndDataAccess();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bloque">bloque al que pertenecen las actividades</param>
        /// <returns></returns>
        public List<ActividadFrontEnd> GetList(BloqueFrontEnd bloqueFrontEnd,string culture)
        {
            List<ActividadFrontEnd> actividades = this._actividadFrontEndDataAccess.GetList(bloqueFrontEnd);

            if (actividades == null)
                return new List<ActividadFrontEnd>();

            var mm = new MaterialFrontEndManager();
            foreach (ActividadFrontEnd a in actividades)
            {
                a.Materiales = mm.GetList(a,culture);
            }
            return actividades;
        }
    }
}
