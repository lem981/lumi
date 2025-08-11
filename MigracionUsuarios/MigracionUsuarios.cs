using System.Collections.Generic;
using System;
using System.ServiceProcess;
using Lumini.BusinessEntities.Envios;
using System.IO;
using Lumini.BusinessLogic.Envios;
using System.Configuration;
using System.Linq;

namespace MigracionUsuarios
{
    public partial class MigracionUsuarios
    {
        string _valorUltimoError = string.Empty;
        DateTime _ultimoLog = new DateTime();
        private System.Timers.Timer tm_spleep;

        enum ConfiguracionKey
        {
            INTERVAL,
            PATH_LOG,
        }

        public void Procesar()
        {
            try
            {
                log("Inicia el procesamiento...");

                ProcesarDestinatariosActualizacionMasiva();

                log("Finaliza el procesamiento...");
            }
            catch (System.Exception ex)
            {

                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            finally
            { }
        }


        string GetConfigValue(ConfiguracionKey value)
        {
            return ConfigurationManager.AppSettings[value.ToString()];
        }

        /// <summary>
        /// Registra el mensage en el archivo log
        /// </summary>
        /// <param name="message"></param>
        void log(string message)
        {
            _valorUltimoError = message;
            _ultimoLog = DateTime.Now;

            string LOG_PATH = GetConfigValue(ConfiguracionKey.PATH_LOG);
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


        private void ProcesarDestinatariosActualizacionMasiva()
        {
            log("Inicio - Procesar destinatarios");

            var em = new EnvioManager();
            int pos = 1;

            List<Destinatario> destinatario = new DestinatarioManager().GetListMigracionUsuarios(ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToLower());

            log("Cantidad de destinatarios: " + destinatario.Count);

            foreach (var dest in destinatario)
            {
                try
                {
                    log("N°: " + pos + " Destinatario recibido: " + dest.ADNickName);
                    em.ActualizarDestinatariosMasivamente(dest);

                    pos++;
                }
                catch (Exception e)
                {
                    var mensaje = "Error al procesar el destinatario: " + dest.ADNickName + " - Error: " + e.Message;
                    log(mensaje + " -- StackTrace: >> " + e.StackTrace + "  -- Target: >> " + e.TargetSite);
                }

            }
               log("Fin - Procesar destinatarios");
            }
    }
}