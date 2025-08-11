using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.EnviosDRM;
using Lumini.BusinessEntities.Envios;
using System.Data;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.Envios;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class MaterialAdjuntoDRMFrontEndManager
    {
        private MaterialAdjuntoDRMFrontEndDataAccess _materialAdjuntoDRMDataAccess = new MaterialAdjuntoDRMFrontEndDataAccess();

        public List<MaterialDRMFrontEnd> GetList(int envioId)
        {
            return _materialAdjuntoDRMDataAccess.GetList(envioId);
        }

    }
}
