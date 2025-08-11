using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;
using System.Data;


namespace Lumini.BusinessLogic.EnviosDRM
{
    public class LogDRMManager
    {

        private LogDRMDataAccess _logDataAccess = new LogDRMDataAccess();
        public void InsertLogDownload(List<LogDescargasDRM> listaDescargas)
        {
            string xmlDescargas = "<?xml version=\"1.0\" encoding=\"utf-16\"?><ArrayOfDescargas>";
            foreach (LogDescargasDRM log in listaDescargas)
            {
                xmlDescargas += "<Descarga>" + 
                                "<IdEnvio>" + log.IdEnvio + "</IdEnvio>" +
                                "<IdMaterial>" + ((log.IdMaterial.HasValue) ? log.IdMaterial.Value.ToString() : "-1") + "</IdMaterial>" +
                                "<FechaDescarga>" + log.FechaDescarga.ToString("yyyy-MM-dd HH:mm:ss.fff") + "</FechaDescarga>" +
                                "<Usuario>" + log.Usuario + "</Usuario>" +
                                "</Descarga>";
            }
            xmlDescargas += "</ArrayOfDescargas>";

            this._logDataAccess.InsertLogDownload(xmlDescargas);
        }

        public void Insert(LogErrorDRM log)
        {
            this._logDataAccess.Insert(log);
        }


        

    }
}
