using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
using System.IO;

namespace Actualizar_GDC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("start");

            RegeneraCarpetas();

            Console.WriteLine("stop");
        }

        public static void RegeneraCarpetas()
        {
            LogManager _logManager = new LogManager();
            var em = new EnvioManager();
            var envios = em.GetListEnviado();
            foreach (var envio in envios)
            {
                try
                {
                    envio.Bloques = new BloqueManager().GetList(envio.IdEnvio);
                    envio.MaterialExtracurricular = new MaterialExtracurricularManager().Get(envio.IdEnvio);
                    envio.estado = new Lumini.BusinessLogic.Envios.EstadoManager().Get(envio.IdEstado);

                    //Re-Generación de carpeta
                    if (envio.IdEstado == (int)Lumini.BusinessLogic.Envios.EnvioManager.EstadoEnvio.Enviado)
                    {
                        new ZipManager().Zipear(envio);
                        em.ActualizarVersion(envio);
                    }

                    Console.WriteLine("Procesado envio: " + envio.Programa + " - " + envio.Modulo);
                }
                catch (Exception ex)
                {
                    _logManager.log(ex.Message + " - IdEnvio: " + envio.IdEnvio + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public static void ProcesaGDC()
        {
            LogManager _logManager = new LogManager();
            EnvioManager _envioManager = new EnvioManager();
            try
            {
                var _gestionDeCambioManager = new GestionDeCambioManager();
                var enviosEnviados = new List<Envio>();
                if (Convert.ToBoolean(_logManager.GetConfigValue(LogManager.ConfiguracionKey.TEST)))
                {
                    var e = _envioManager.GetFromID(Convert.ToInt32(_logManager.GetConfigValue(LogManager.ConfiguracionKey.ID_ENVIO)));
                    enviosEnviados.Add(e);
                }
                else
                {
                    enviosEnviados = new EnvioManager().GetListEnviado();
                }

                foreach (var envio in enviosEnviados)
                {
                    envio.GestionesDeCambio = _gestionDeCambioManager.GetList(envio.IdEnvio);
                    var GestionesDeCambioActualizadas = new SiplacManager().GetGestionesCambio(envio.IdModulo, envio.IdMateria, new List<GestionDeCambio>(envio.GestionesDeCambio), true);
                    var GestionesDeCambioDeBloque = new List<GestionDeCambio>(GestionesDeCambioActualizadas.Where(x => x.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Bloque)));
                    var gestionesDeCambioNuevas = new List<GestionDeCambio>();

                    foreach (var gdc in envio.GestionesDeCambio)
                    {
                        var gdcBloqueViejas = GestionesDeCambioDeBloque.Where(g => g.IdSiplac.Equals(gdc.IdSiplac) && g.IdBloqueSiplac != gdc.IdBloqueSiplac && !g.CambioAplicado).ToList();
                        foreach (var gdcBloque in gdcBloqueViejas)
                        {
                            gestionesDeCambioNuevas.Add(gdcBloque);
                        }

                    }

                    foreach (var gdc in gestionesDeCambioNuevas)
                    {
                        envio.GestionesDeCambio.Add(gdc);
                    }


                    foreach (GestionDeCambio gestionDeCambio in envio.GestionesDeCambio)
                    {
                        if (!gestionDeCambio.CambioAplicado)
                        {
                            new ReflectionManager().setId(gestionDeCambio, "IdEnvio", envio.IdEnvio);
                            new ReflectionManager().setId(gestionDeCambio, "Fecha", DateTime.Now.AddMonths(-2));
                            _gestionDeCambioManager.Insert(gestionDeCambio);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logManager.log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
        }
    }    

    public class LogManager
    {
        public string _valorUltimoError = string.Empty;
        public DateTime _ultimoLog = new DateTime();

        public string GetConfigValue(ConfiguracionKey value)
        {
            return System.Configuration.ConfigurationSettings.AppSettings[value.ToString()];
        }

        public enum ConfiguracionKey
        {
            INTERVAL_LOG,
            PATH_LOG,
            ID_ENVIO,
            TEST
        }

        public void log(string message)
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
    }
}
