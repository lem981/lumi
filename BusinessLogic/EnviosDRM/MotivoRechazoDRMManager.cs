using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class MotivoRechazoDRMManager
    {

        private MotivoRechazoDRMDataAccess _motivoRechazoDataAccess = new MotivoRechazoDRMDataAccess();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<MotivoRechazoDRM> GetList()
        {
            return this._motivoRechazoDataAccess.GetList();
        }
    }
}
