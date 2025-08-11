using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace DecidirManager
{

    public class Log
    {
        public static void LogWrite(string message)
        {
            string LOG_PATH = ConfigurationSettings.AppSettings["PATH_ERROR"];
            if (File.Exists(LOG_PATH))
            {
                StreamReader _stRead = new StreamReader(LOG_PATH);
                IList<string> _str = new List<string>();
                string _linea;
                while ((_linea = _stRead.ReadLine()) != null)
                    _str.Add(_linea);

                _stRead.Close();

                StreamWriter _writerFile = new StreamWriter(LOG_PATH);
                foreach (string _s in _str)
                    _writerFile.WriteLine(_s);

                _writerFile.WriteLine(message);
                _writerFile.Close();
            }
            else
            {
                TextWriter _sr = new StreamWriter(LOG_PATH);
                _sr.WriteLine(message);
                _sr.Close();
            }
        }

    }
}
