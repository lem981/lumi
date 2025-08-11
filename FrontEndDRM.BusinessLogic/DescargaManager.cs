using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using FrontEndDRM.BusinessLogic.MaterialDRM_WS;
using ICSharpCode.SharpZipLib.Zip;

namespace FrontEndDRM.BusinessLogic
{
    public class DescargaManager
    {
        private LogManager _logManager      = new LogManager();
        private ZipDRMManager _zipDRMManager = new ZipDRMManager();
        private int MINUTOS_EXPIRACION      = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_MIN_EXPIRACION"]);
        private string DIRECTORIO           = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_DESTINO_ENVIO"];
        private string _marcaIAE            = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_IAE"];
        private string _marcaGenerica       = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_GENERICA"];
        string _marcaProfesor               = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_PROFESOR"];
        string _marcaParticular             = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_PARTICULAR"];
        string _marcaInstitucion            = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_INSTITUCION"];
        string _marcaMiembro                = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_MIEMBRO"];
        string _marcaAustral                = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_AUSTRAL"];
        string _marcaOrganizacion           = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_DRM_ORGANIZACION_NO_ACADEMICA"];
        private string temp_path            = System.Configuration.ConfigurationSettings.AppSettings["TEMP_PATH"];
    
        private int MAX_NAME_FILE = 87;
        private int MAX_NAME_DIR = 112;
        
        public byte[] DescargarMaterial(int IdEnvio, int IdMaterial, string UserName)
        {
            byte[] _buffer = null;
            try
            {
                List<LogDescargasDRM> listaDescargas = new List<LogDescargasDRM>();
                listaDescargas.Add(new LogDescargasDRM()
                {
                    FechaDescarga   = DateTime.Now,
                    IdEnvio         = System.Convert.ToInt32(IdEnvio),
                    IdMaterial      = IdMaterial,
                    Usuario         = UserName
                });

                _logManager.LogDownload(listaDescargas);
              
                _buffer         = (new EnvioDRMManager()).GeneraPDFconMarcaAgua(IdEnvio, IdMaterial, UserName, false, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion,_marcaOrganizacion);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _buffer;
        }



        public byte[] DescargarMaterialAcademico(int IdEnvio, int IdMaterial, string UserName)
        {
            byte[] _buffer = null;
            try
            {
                List<LogDescargasDRM> listaDescargas = new List<LogDescargasDRM>();
                listaDescargas.Add(new LogDescargasDRM()
                {
                    FechaDescarga   = DateTime.Now,
                    IdEnvio         = System.Convert.ToInt32(IdEnvio),
                    IdMaterial      = IdMaterial,
                    Usuario         = UserName
                });

                _logManager.LogDownload(listaDescargas);

                _buffer = (new EnvioDRMManager()).GeneraPDFconMarcaAgua(IdEnvio, IdMaterial, UserName, true, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion, _marcaOrganizacion);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _buffer;
        }

        public FileStream DescargarMaterialAcademicoZip(int IdEnvio, int IdMaterial, string UserName, string Material)
        {

            try
            {
                List<LogDescargasDRM> listaDescargas = new List<LogDescargasDRM>();
                listaDescargas.Add(new LogDescargasDRM()
                {
                    FechaDescarga   = DateTime.Now,
                    IdEnvio         = System.Convert.ToInt32(IdEnvio),
                    IdMaterial      = IdMaterial,
                    Usuario         = UserName
                });

                _logManager.LogDownload(listaDescargas);


                Byte[] _document    = null;
                _document = (new EnvioDRMManager()).GeneraPDFconMarcaAgua(IdEnvio, IdMaterial, UserName, true, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion, _marcaOrganizacion);

                return _zipDRMManager.ZipMaterial(Material, _document);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public FileStream DescargarMaterialZip(int IdEnvio, int IdMaterial, string UserName, string Material)
        {

            try
            {
                List<LogDescargasDRM> listaDescargas = new List<LogDescargasDRM>();
                listaDescargas.Add(new LogDescargasDRM()
                {
                    FechaDescarga   = DateTime.Now,
                    IdEnvio         = System.Convert.ToInt32(IdEnvio),
                    IdMaterial      = IdMaterial,
                    Usuario         = UserName
                });

                _logManager.LogDownload(listaDescargas);

                Byte[] _document = null;
                _document = (new EnvioDRMManager()).GeneraPDFconMarcaAgua(IdEnvio, IdMaterial, UserName, false, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion, _marcaOrganizacion);
                var titulo = Material.Split('.');
                return _zipDRMManager.ZipMaterial(titulo[0], _document);

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public FileStream DescargarEnvioZip(int IdEnvio, string UserName)
        {

            try
            {
                List<LogDescargasDRM> listaDescargas = new List<LogDescargasDRM>();
                listaDescargas.Add(new LogDescargasDRM()
                {
                    FechaDescarga   = DateTime.Now,
                    IdEnvio         = System.Convert.ToInt32(IdEnvio),
                    IdMaterial      = null,
                    Usuario         = UserName
                });

                _logManager.LogDownload(listaDescargas);

                Entities.EnvioDRMFrontEnd envio = (new EnvioDRMManager()).Get(IdEnvio);

                return _zipDRMManager.ZipearEnvio(envio, UserName, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion, _marcaOrganizacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Dado un titulo, si el mismo supera el maximo permitido es truncado.
        /// </summary>
        /// <param name="titulo">Título del material a validar.</param>
        /// <returns>Titulo ingresado, si el mismo supera el maximo permitido es truncado.</returns>
        private string TruncateTitulo(string titulo)
        {
            if (titulo.Length > MAX_NAME_FILE)
                titulo = titulo.Remove(MAX_NAME_FILE) + "...";

            return titulo;
        }

        private FileStream GetArchivo(string descarga)
        {
            return File.OpenRead(descarga);
        }

        private void ValidarFechaExpiracion(DateTime fecha)
        {
            TimeSpan dif = DateTime.Now.Subtract(fecha);

            //if (dif.Minutes > MINUTOS_EXPIRACION)
            //    throw new Exception("Se exedio el limite establecido paraa realizar la descarga");
        }

     


    }
}
