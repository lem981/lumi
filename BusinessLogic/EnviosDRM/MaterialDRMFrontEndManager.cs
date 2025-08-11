using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.EnviosDRM;
using System.Data;
using Lumini.DataAccess.EnviosDRM;
using System.IO;
using System.Configuration;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities;


namespace Lumini.BusinessLogic.EnviosDRM
{
    public class MaterialDRMFrontEndManager
    {

        private MaterialDRMFrontEndDataAccess _materialDRMDataAccess = new MaterialDRMFrontEndDataAccess();

        public List<MaterialDRMFrontEnd> GetList(int envioId)
        {
            return this._materialDRMDataAccess.GetList(envioId);
        }

    }
}
