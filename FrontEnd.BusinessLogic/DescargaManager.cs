using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using FrontEnd.BusinessLogic.MaterialDigital_WS;

namespace FrontEnd.BusinessLogic
{
    public class DescargaManager
    {
        private LogManager _logManager = new LogManager();
        private int MINUTOS_EXPIRACION = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_MIN_EXPIRACION"]);
        private string DIRECTORIO = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_DESTINO_ENVIO"];

        private int MAX_NAME_FILE = 87;
        private int MAX_NAME_DIR = 112;

        public FileStream DescargarMaterial(string linkParams, int idModulo, DateTime fechaBloque, DateTime fechaGrilla, int idBloque, int idMaterial, string usuario, string nombreArchivo)
        {
            // ######################################################################################
            // Formato [linkParams]    -->>   IdEnvio|VersionCarpeta|IdPrograma
            // Ejemplo [linkParams]    -->>   520|12|2538
            // ######################################################################################

            string[] parametros = linkParams.Split('|');
            string idEnvio = parametros[0];
            int versioncarpeta = System.Convert.ToInt32(parametros[1]);
            int idPrograma = System.Convert.ToInt32(parametros[2]);

            try
            {
                List<LogDescargas> listaDescargas = new List<LogDescargas>();
                listaDescargas.Add(new LogDescargas() { FechaBloque = fechaBloque,
                                                        FechaDescarga = DateTime.Now, 
                                                        FechaGrilla = null, 
                                                        IdBloque = idBloque, 
                                                        IdEnvio = System.Convert.ToInt32(idEnvio), 
                                                        IdMaterial = idMaterial, 
                                                        IdModulo = idModulo, 
                                                        idPrograma = idPrograma, 
                                                        Usuario = usuario , 
                                                        VersionCarpeta = versioncarpeta });
                _logManager.LogDownload(listaDescargas);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return GetMaterial(idEnvio + "_" + versioncarpeta, nombreArchivo);
        }

        public FileStream DescargarMaterialZip(string linkParams, int idModulo, DateTime fechaBloque, DateTime fechaGrilla, int idBloque, int idMaterial, string usuario, string nombreArchivo)
        {
            // ######################################################################################
            // Formato [linkParams]    -->>   IdEnvio|VersionCarpeta|IdPrograma
            // Ejemplo [linkParams]    -->>   520|12|2538
            // ######################################################################################

            string[] parametros = linkParams.Split('|');
            string idEnvio = parametros[0];
            int versioncarpeta = System.Convert.ToInt32(parametros[1]);
            int idPrograma = System.Convert.ToInt32(parametros[2]);

            try
            {
                List<LogDescargas> listaDescargas = new List<LogDescargas>();
                listaDescargas.Add(new LogDescargas()
                {
                    FechaBloque = fechaBloque,
                    FechaDescarga = DateTime.Now,
                    FechaGrilla = null,
                    IdBloque = idBloque,
                    IdEnvio = System.Convert.ToInt32(idEnvio),
                    IdMaterial = idMaterial,
                    IdModulo = idModulo,
                    idPrograma = idPrograma,
                    Usuario = usuario,
                    VersionCarpeta = versioncarpeta
                });
                _logManager.LogDownload(listaDescargas);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return GetArchivo(idEnvio + "_" + versioncarpeta, ConvertirCaracteresInvalidos(nombreArchivo) + ".zip");
        }


        public FileStream DescargaMaterialExtracurricular(string linkParams)
        {
            // ######################################################################################
            // Formato [linkParams]    -->>   IdEnvio|VersionCarpeta|IdPrograma|nombreArchivo
            // Ejemplo [linkParams]    -->>   520|12|2538|presentacion_programa.pdf
            // ######################################################################################

            string[] parametros = linkParams.Split('|');
            string idEnvio = parametros[0];
            string versioncarpeta = parametros[1];
            string nombreArchivo = parametros[3];
            
            string titulo = ConvertirCaracteresInvalidos(nombreArchivo);

            titulo=Path.GetFileNameWithoutExtension(titulo);
            
            return GetMaterial(idEnvio + "_" + versioncarpeta, titulo);
        }

        private string cambiarExtension(string nombreArchivo)
        {
            return Path.GetFileNameWithoutExtension(nombreArchivo) + ".pdf";
        }

        private string GetNombreArchivoBloque(string materia, string horario, DateTime fechaBloque)
        {
            var tituloArchivo = materia;
            return DescargaManager.ConvertirCaracteresInvalidos(tituloArchivo + " " + fechaBloque.ToString("dd-MM-yyyy") + " " + horario);
        }

        public FileStream DescargarBloque(string linkParams, int idModulo, DateTime fechaBloque, int idBloque, string usuario, string materia, string horario)
        {
            // ######################################################################################
            // Formato [linkParams]    -->>   IdEnvio|VersionCarpeta|IdPrograma
            // Ejemplo [linkParams]    -->>   520|12|2538
            // ######################################################################################

            string[] parametros = linkParams.Split('|');
            string idEnvio = parametros[0];
            int versioncarpeta = System.Convert.ToInt32(parametros[1]);
            int idPrograma = System.Convert.ToInt32(parametros[2]);
            string tituloArchivo = GetNombreArchivoBloque(materia, horario, fechaBloque);

            try
            {
                List<LogDescargas> listaDescargas = new List<LogDescargas>();
                listaDescargas.Add(new LogDescargas()
                {
                    FechaBloque = fechaBloque,
                    FechaDescarga = DateTime.Now,
                    FechaGrilla = null,
                    IdBloque = idBloque,
                    IdEnvio = System.Convert.ToInt32(idEnvio),
                    IdMaterial = null,
                    IdModulo = idModulo,
                    idPrograma = idPrograma,
                    Usuario = usuario,
                    VersionCarpeta = versioncarpeta
                });
                _logManager.LogDownload(listaDescargas);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return GetArchivo(idEnvio + "_" + versioncarpeta, ConvertirCaracteresInvalidos(tituloArchivo) + ".zip");
        }

        public FileStream DescargarBloquePorFecha(string linkParams, int idModulo, DateTime fechaGrilla, string usuario)
        {
            // ######################################################################################
            // Formato [linkParams]    -->>   IdEnvio|VersionCarpeta|IdPrograma
            // Ejemplo [linkParams]    -->>   520|12|2538
            // ######################################################################################

            string[] parametros = linkParams.Split('|');
            string idEnvio = parametros[0];
            int versioncarpeta = System.Convert.ToInt32(parametros[1]);
            int idPrograma = System.Convert.ToInt32(parametros[2]);

            try
            {
                List<LogDescargas> listaDescargas = new List<LogDescargas>();
                listaDescargas.Add(new LogDescargas()
                {
                    FechaBloque = null,
                    FechaDescarga = DateTime.Now,
                    FechaGrilla = fechaGrilla,
                    IdBloque = null,
                    IdEnvio = System.Convert.ToInt32(idEnvio),
                    IdMaterial = null,
                    IdModulo = idModulo,
                    idPrograma = idPrograma,
                    Usuario = usuario,
                    VersionCarpeta = versioncarpeta
                });
                _logManager.LogDownload(listaDescargas);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return GetArchivo(idEnvio + "_" + versioncarpeta, DescargaManager.GetFormatoFechaBloque(fechaGrilla) + ".zip");
        }

        public FileStream DescargarEnvio(string linkParams, int idModulo, string usuario)
        {
            // ######################################################################################
            // Formato [linkParams]    -->>   IdEnvio|VersionCarpeta|IdPrograma
            // Ejemplo [linkParams]    -->>   520|12|2538
            // ######################################################################################

            string[] parametros = linkParams.Split('|');
            string idEnvio = parametros[0];
            int versioncarpeta = System.Convert.ToInt32(parametros[1]);
            int idPrograma = System.Convert.ToInt32(parametros[2]);
            try
            {
                List<LogDescargas> descargas = new List<LogDescargas>();
                descargas.Add(new LogDescargas { FechaDescarga = DateTime.Now, FechaBloque = null, FechaGrilla = null, IdBloque = null, IdEnvio = System.Convert.ToInt32(idEnvio), IdMaterial = null, idPrograma = System.Convert.ToInt32(idPrograma), IdModulo = idModulo, Usuario = usuario, VersionCarpeta = System.Convert.ToInt32(versioncarpeta) });
                _logManager.LogDownload(descargas);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return GetArchivo(idEnvio + "_" + versioncarpeta, "IAE.zip");
        }

        public static string ConvertirCaracteresInvalidos(string directorio)
        {
            var builder = new StringBuilder();
            char[] invalid = System.IO.Path.GetInvalidFileNameChars();

            foreach (var cur in directorio)
            {
                if (!invalid.Contains(cur))
                {
                    builder.Append(cur);
                }
            }
            var fileName = builder.ToString();

            var arrayCaracteresInvalidos = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_INVALIDOS_ARCHIVO"].Split('|');
            var arrayCaracteresReemplazo = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_REEMPLAZO"].Split('|');
            for (var i = 0; i < arrayCaracteresInvalidos.Length; i++)
            {
                if (fileName.Contains(arrayCaracteresInvalidos[i]))
                {
                    fileName = fileName.Replace(arrayCaracteresInvalidos[i], arrayCaracteresReemplazo[i]);
                }
            }

            return fileName;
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

        private FileStream GetArchivo(string idEnvio, string descarga)
        {
            return File.OpenRead(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + descarga);
        }

        private void ValidarFechaExpiracion(DateTime fecha)
        {
            TimeSpan dif = DateTime.Now.Subtract(fecha);

            //if (dif.Minutes > MINUTOS_EXPIRACION)
            //    throw new Exception("Se exedio el limite establecido paraa realizar la descarga");
        }

        public static string GetFormatoFechaBloque(DateTime fecha)
        {
            string fechaCustom = fecha.ToString("dd-MM-yyyy");
            string diaDeSemana = String.Empty;
            switch (fecha.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    diaDeSemana = "LUN ";
                    break;
                case DayOfWeek.Tuesday:
                    diaDeSemana = "MAR ";
                    break;
                case DayOfWeek.Wednesday:
                    diaDeSemana = "MIE ";
                    break;
                case DayOfWeek.Thursday:
                    diaDeSemana = "JUE ";
                    break;
                case DayOfWeek.Friday:
                    diaDeSemana = "VIE ";
                    break;
                case DayOfWeek.Saturday:
                    diaDeSemana = "SAB ";
                    break;
                case DayOfWeek.Sunday:
                    diaDeSemana = "DOM ";
                    break;
            }

            return diaDeSemana + fechaCustom + " IAE";
        }


        private FileStream GetMaterial(string idEnvio, string titulo)
        {

            if (File.Exists(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + ConvertirCaracteresInvalidos(titulo) + ".pdf"))
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".pdf");
            else if (File.Exists(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + ConvertirCaracteresInvalidos(titulo) + ".doc"))
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".doc");
            else if (File.Exists(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + ConvertirCaracteresInvalidos(titulo) + ".docx"))
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".docx");
            else if (File.Exists(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + ConvertirCaracteresInvalidos(titulo) + ".xls"))
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".xls");
            else if (File.Exists(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + ConvertirCaracteresInvalidos(titulo) + ".xlsx"))
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".xlsx");
            else if (File.Exists(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + ConvertirCaracteresInvalidos(titulo) + ".ppt"))
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".ppt");
            else if (File.Exists(DIRECTORIO + idEnvio + Path.DirectorySeparatorChar + ConvertirCaracteresInvalidos(titulo) + ".pptx"))
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".pptx");
            else
                return GetArchivo(idEnvio, ConvertirCaracteresInvalidos(titulo) + ".txt");
        }



    }
}
