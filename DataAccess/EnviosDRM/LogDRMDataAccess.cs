using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.EnviosDRM;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Lumini.DataAccess.EnviosDRM
{
    public class LogDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        public void InsertLogDownload(string xmlDescargas)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Log_Descargas_Ins_sp", xmlDescargas);
        }

        public void Insert(LogErrorDRM log)
        {
            if (log == null)
                throw new ArgumentException(this.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Log_Error_Ins_sp", log.Fecha, log.MensajeError, log.StackTrace, log.TipoExcepcion, log.Mail, log.UserName, log.IdEnvio);
        }
    }
}
