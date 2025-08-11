using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Lumini.BusinessLogic.Enumeraciones;

namespace Lumini.BusinessLogic.Log
{
    public class logManager
    {
        #region < Atriburos Privados >

        static string LOG_PATH
        { get { return ConfigurationSettings.AppSettings["LOG_PATH"];} }

        #endregion < Atributos Privados >

        #region < Metodos Publicos >

        /// <summary>
        /// Escribo el error en el archivo log
        /// </summary>
        /// <param name="message"></param>
        /// <param name="process"></param>
        /// <param name="modulos"></param>
        public static void LogError(string message, Procesos process, Modulos modulos)
        {
            EscribirLog(message, process, modulos,logType.Error);
        }


        public static void LogInfo(string message)
        {
            log(message);
        }


        #endregion < Metodos Publicos >

        static void log(string message)
        {
            message = string.Format("[Fecha Hora:{0}]\n Message:{1}\n", DateTime.Now.ToString(), message);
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


        #region < Metodos Privados >

        /// <summary>
        /// Manego el archivo de log
        /// </summary>
        /// <param name="message"></param>
        /// <param name="process"></param>
        /// <param name="modulos"></param>
        /// <param name="tipo"></param>
        static void EscribirLog(string message, Procesos process,  Modulos modulo, logType tipo)
        { 
            //Abro el archivo
            if (File.Exists(LOG_PATH))
            {
                StreamReader _stRead = new StreamReader(LOG_PATH);
                IList<string> _str = new List<string>();
                string _linea;
                while((_linea = _stRead.ReadLine())!=null)
                    _str.Add(_linea);

                _stRead.Close();

                StreamWriter _writerFile = new StreamWriter(LOG_PATH);
                foreach(string _s in _str )
                    _writerFile.WriteLine(_s);

                _writerFile.WriteLine(HtmlString(message,process.ToString(),modulo.ToString(),tipo.ToString()));
                _writerFile.Close();
            }
            else
            {
                TextWriter _sr = new StreamWriter(LOG_PATH);
                _sr.WriteLine(string.Format("<div style=\"width:100%; textalign:Center;\"><p style=\"text-align:center; color:Red;font-size:24px\">Lumini System Error</p></div>" ));
                _sr.WriteLine(HtmlString(message, process.ToString(), modulo.ToString(), tipo.ToString()));
                _sr.Close();
            }

        }

        /// <summary>
        /// Armo el texto en formato html
        /// </summary>
        /// <param name="message"></param>
        /// <param name="process"></param>
        /// <param name="modulo"></param>
        /// <param name="tipo"></param>
        /// <returns></returns>
        static string HtmlString(string message, string process, string modulo,string tipo)
        {

            return string.Format("<table cellpadding=\"0\" cellspacing=\"0\" style=\"border: Solid 1px Black;\"><tr><td style=\"background-color:#c8ced3; width:30px;\">Tipo</td><td style=\"background-color:#c8ced3; width:80px;\">Fecha</td><td style=\"background-color:#c8ced3;width:300px;\">Modulo:</td><td style=\"background-color:#c8ced3;width:300px;\">Proceso</td><td style=\"background-color:#c8ced3;width:100%;\">Error</td></tr><tr><td style=\"border:Solid 1px Black;width:300px;\">{4}</td><td style=\"border:Solid 1px Black;width:300px;\">{0}</td><td style=\"border:Solid 1px Black;width:300px;\">{1}</td><td style=\"border:Solid 1px Black;width:300px;\">{2}</td><td style=\"border:Solid 1px Black;width:300px;\">{3}</td></tr></Table>", DateTime.Now.ToString(), modulo, process, ReplaceNewlines(message, ""), tipo);
        }

        #endregion < Metodos Privados >

        public enum logType
        {
            Error,
            Warign,
            Notification,
            MaterialDigital
        }

        static string ReplaceNewlines(string blockOfText, string replaceWith)
        {
            return blockOfText.Replace("\r\n", replaceWith).Replace("\n", replaceWith).Replace("\r", replaceWith).Replace("<br/>", replaceWith);
        }

    }
}
