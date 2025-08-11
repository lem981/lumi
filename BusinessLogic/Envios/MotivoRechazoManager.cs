using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class MotivoRechazoManager
    {

        private MotivoRechazoDataAccess _motivoRechazoDataAccess = new MotivoRechazoDataAccess();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<MotivoRechazo> GetList()
        {
            return this._motivoRechazoDataAccess.GetList();
        }
    }
}
