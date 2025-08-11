using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.EnviosDRM;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class EstadoLogDRMManager
    {
        private EstadoLogDRMDataAccess _estadoDRMDataAccess = new EstadoLogDRMDataAccess();

        public void Insert(int idEnvio, int idEstadoNuevo, int idEstadoViejo, string usuario)
        {
            this._estadoDRMDataAccess.Insert(idEnvio, idEstadoNuevo, idEstadoViejo, usuario);
        }
    }
}
