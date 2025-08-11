using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.IO;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
using System.Configuration;

namespace MaterialDigital.Eliminador
{
    partial class Eliminador : ServiceBase
    {
        
        string _valorUltimoError = string.Empty;
        DateTime _ultimoLog = new DateTime();
        private string directorioDestino = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_DESTINO_ENVIO"];
        public Eliminador()
        {
            InitializeComponent();
        }

        void tm_spleep_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            tm_spleep.Stop();
            try
            {
                tm_spleep.Stop();
                EliminarCarpetas();
            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }

            tm_spleep.Start();
        }

        public void EliminarCarpetas() 
        {
            var em = new EnvioManager();
            List<Envio> envios = em.GetListEnviadoEliminador();
            envios= envios.Concat(em.GetListEnCalidad()).ToList() ;
            foreach (var envio in envios)
            {
                string path = String.Empty;
                for (int i = (envio.VersionCarpeta-1); i >= 0; i--)
                {
                    path =directorioDestino + envio.IdEnvio + "_" + i;

                    if (Directory.Exists(path))
                    {
                        Directory.Delete(path,true);
                        log("Se ha borrado la carpeta [" + envio.IdEnvio.ToString() + "_" + i + "]");
                    }

                    //Borra las carpetas que se usan para sincronizar con el CAMPUS VIRTUAL
                    path = directorioDestino + envio.IdEnvio + "_" + i + "_CV";
                    if (Directory.Exists(path))
                    {
                        Directory.Delete(path, true);
                        log("Se ha borrado la carpeta [" + envio.IdEnvio.ToString() + "_" + i + "_CV]");
                    }
                }
            }

            //Elimina las Carpetas de todos aquellos Envíos de Programas que ya terminaron y han 
            //pasado más de 3 meses que terminaron.
            List<Envio> enviosTerminados = em.GetEnviosProgramasTerminados();
            foreach (var envio in enviosTerminados)
            {
                string path = String.Empty;
                for (int i = 40; i >= 0; i--)
                {
                    path = directorioDestino + envio.IdEnvio.ToString() + "_" + i;
                    if (Directory.Exists(path))
                    {
                        Directory.Delete(path, true);
                        log("Se ha borrado la carpeta [" + envio.IdEnvio.ToString() + "_" + i + "]");
                    }

                    path = directorioDestino + envio.IdEnvio.ToString() + "_" + i + "_CV";
                    if (Directory.Exists(path))
                    {
                        Directory.Delete(path, true);
                        log("Se ha borrado la carpeta [" + envio.IdEnvio.ToString() + "_" + i + "_CV]");
                    }
                }
            }
        } 

        /// <summary>
        /// Registra el mensage en el archivo log
        /// </summary>
        /// <param name="message"></param>
        void log(string message)
        {
            if (_valorUltimoError.Equals(message) && (DateTime.Now - _ultimoLog).Minutes < int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL_LOG)))
                return;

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

        string GetConfigValue(ConfiguracionKey value)
        {
            return ConfigurationSettings.AppSettings[value.ToString()];
        }

        /// <summary>
        /// Enumera las key del webConfig
        /// </summary>
        enum ConfiguracionKey
        {
            INTERVAL,
            INTERVAL_LOG,
            PATH_LOG
            
        }

        protected override void OnStart(string[] args)
        {
            log("Start");

            tm_spleep.Interval = ((int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL)) * 60) * 1000);
            tm_spleep.Start();
        }

        protected override void OnStop()
        {
            tm_spleep.Stop();
            log("Stop");
        }

        protected override void OnPause()
        {
            log("Pause");
        }
    }
    
}
