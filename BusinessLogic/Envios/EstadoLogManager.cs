using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class EstadoLogManager
    {
        private EstadoLogDataAccess _estadoDataAccess = new EstadoLogDataAccess();

        public void Insert(int idEnvio, int idEstadoNuevo, int idEstadoViejo, string usuario)
        {
            this._estadoDataAccess.Insert(idEnvio, idEstadoNuevo, idEstadoViejo, usuario);
        }
    }
}
