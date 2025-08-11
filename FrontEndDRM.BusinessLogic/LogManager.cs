using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using FrontEndDRM.BusinessLogic.MaterialDRM_WS;

namespace FrontEndDRM.BusinessLogic
{
    public class LogManager
    {
        private MaterialDRMSoapClient _service = new MaterialDRMSoapClient();

        public void LogDownload(List<LogDescargasDRM> listaDescargas)
        {
            _service.LogInDatabase(listaDescargas.ToArray());
        }

        public void Log(string message,string stackTrace)
        {
            string LOG_PATH = System.Configuration.ConfigurationSettings.AppSettings["PATH_LOG"];
            string logFile  = LOG_PATH + "\\LogFrontEndDRM-" + DateTime.Now.Date.ToString("dd-MM-yy") +".txt";
            message         = string.Format("[Fecha Hora:{0}]\n Message:{1}\n", DateTime.Now.ToString(), message);
           
            if (File.Exists(logFile))
            {
                StreamReader _stRead = new StreamReader(logFile);
                IList<string> _str = new List<string>();
                string _linea;
                while ((_linea = _stRead.ReadLine()) != null)
                    _str.Add(_linea);

                _stRead.Close();

                StreamWriter _writerFile = new StreamWriter(logFile);
                foreach (string _s in _str)
                    _writerFile.WriteLine(_s);

                _writerFile.WriteLine("Error: " + message);
                _writerFile.WriteLine("Stack Trace: " + stackTrace);
                _writerFile.Close();
            }
            else
            {
                TextWriter _sr = new StreamWriter(logFile);
                _sr.WriteLine("Error: "+message);
                _sr.WriteLine("Stack Trace: " + stackTrace);
                _sr.Close();
            }

        }
    }
}
