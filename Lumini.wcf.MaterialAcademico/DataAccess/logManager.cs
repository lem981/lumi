using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Text;
using System.IO;

namespace Lumini.wcf.MaterialAcademico.DataAccess
{
    public class logManager
    {
        static string LOG_PATH
        { get { return ConfigurationSettings.AppSettings["LOG_PATH"]; } }

        /// <summary>
        /// Manego el archivo de log
        /// </summary>
        /// <param name="message"></param>
        /// <param name="process"></param>
        /// <param name="modulos"></param>
        /// <param name="tipo"></param>
        public static void EscribirLog(string message)
        {
            //Abro el archivo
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

                _writerFile.WriteLine(DateTime.Now.ToString());
                _writerFile.WriteLine(message);
                _writerFile.WriteLine("*".PadRight(100,char.Parse("*")));
                _writerFile.Close();
            }
            else
            {
                TextWriter _sr = new StreamWriter(LOG_PATH);
                _sr.WriteLine(DateTime.Now.ToString());
                _sr.WriteLine(message);
                _sr.WriteLine("*".PadRight(100, char.Parse("*")));
                _sr.Close();
            }

        }
    }
}
