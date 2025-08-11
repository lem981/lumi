using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class MaterialFrontEndManager
    {
        private MaterialFrontEndDataAccess _matarialFrontEndDataAccess = new MaterialFrontEndDataAccess();

        public List<MaterialFrontEnd> GetList(ActividadFrontEnd actividad,string culture)
        {
            return _matarialFrontEndDataAccess.GetList(actividad,culture);
        }
    }
}
