using System;
using System.Collections;
using System.Text;
using log4net.Config;

namespace Lumini_PDF_Encryptation
{
    public class LogManager
    {
        private LogManager()
        {
        }

        public static void Debug(string fuente, string mensaje)
        {
            XmlConfigurator.Configure();
            var log = log4net.LogManager.GetLogger(fuente);
            log.Debug(mensaje);
        }

        public static void Debug(string fuente, string mensaje, Exception ex)
        {
            XmlConfigurator.Configure();
            var log = log4net.LogManager.GetLogger(fuente);
            log.Debug(mensaje, ex);
        }

        public static void Debug(string fuente, string mensaje, Hashtable hash)
        {
            XmlConfigurator.Configure();
            var log = log4net.LogManager.GetLogger(fuente);
            var sb = new StringBuilder();
            sb.Append(mensaje);
            foreach (DictionaryEntry entry in hash)
            {
                sb.Append(Environment.NewLine + "Parametro-> " + entry.Key + ": " + entry.Value);
            }
            log.Debug(sb.ToString());
        }

        public static void Error(string fuente, string metodo, string error)
        {
            XmlConfigurator.Configure();
            var log = log4net.LogManager.GetLogger(fuente);
            log.Error(MessageFormat(metodo, error));
        }

        public static void Error(string fuente, string metodo, string error, Exception ex)
        {
            XmlConfigurator.Configure();
            var log = log4net.LogManager.GetLogger(fuente);
            log.Error(MessageFormat(metodo, error), ex);
        }

        public static void Error(string fuente, Hashtable hash, Exception ex)
        {
            XmlConfigurator.Configure();
            var log = log4net.LogManager.GetLogger(fuente);
            var sb = new StringBuilder();
            foreach (DictionaryEntry entry in hash)
            {
                sb.Append(Environment.NewLine + "Parametro-> " + entry.Key + ": " + entry.Value);
            }
            log.Error(sb.ToString(), ex);
        }

        private static string MessageFormat(string metodo, string error)
        {
            return "Método: " + metodo + ". -->" + " Error: " + error;
        }
    }
}


