using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace Lumini.DataAccess.Envios
{
    public class EstadoLogDataAccess
    {
        public void Insert(int idEnvio, int idEstadoNuevo, int idEstadoViejo, string usuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Envio_Estado_Log_Ins_sp", idEnvio, idEstadoNuevo, idEstadoViejo, usuario, DateTime.Now);
        }
    }
}
