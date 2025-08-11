using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using System.Threading;
using Lumini.BusinessEntities.EnviosDRM;



namespace FrontEndDRM.BusinessLogic
{
    public class ZipDRMManager
    {
        private string temp_path                    = System.Configuration.ConfigurationSettings.AppSettings["TEMP_PATH"];
        private string[] arrayCaracteresInvalidos   = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_INVALIDOS_ARCHIVO"].Split('|');
        private string[] arrayCaracteresReemplazo   = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_REEMPLAZO"].Split('|');
        private int  MAX_NAME_FILE = 50;

        private void AgregarMaterial(ZipFile zip, string material, Byte[] _document)
        {

            Random rnd = new Random();
            string filename = ConvertirCaracteresInvalidos(TruncateTitulo(material)) + rnd.Next(100, 9999);

            try
            {
                FileStream _fileDoc = new FileStream(temp_path + filename + ".pdf", FileMode.CreateNew, FileAccess.Write);
                _fileDoc.Write(_document, 0, (_document.Length));
                _fileDoc.Close();

                zip.Add(temp_path + filename + ".pdf", filename + ".pdf");
            }
            catch (Exception ex)
            {
                throw ex;
            }
          
        }

        public FileStream ZipMaterial(string material, Byte[] _document)
        {
            Random rnd = new Random();
            string filename = ConvertirCaracteresInvalidos(TruncateTitulo(material)) + rnd.Next(100, 9999);

            try
            {
                if (!Directory.Exists(temp_path))
                    Directory.CreateDirectory(temp_path);

                ZipFile zip = ZipFile.Create(temp_path + filename + ".zip");
                zip.BeginUpdate();

                AgregarMaterial(zip, material, _document);

                zip.CommitUpdate();
                zip.Close();

                return GetArchivo(temp_path + filename + ".zip");

            }
            catch (Exception ex)
            {
                throw ex;
            }
            
        }

        public FileStream ZipearEnvio(Entities.EnvioDRMFrontEnd envio, string UserName, string _marcaIAE, string _marcaGenerica, string _marcaProfesor, string _marcaParticular, string _marcaMiembro, string _marcaAustral, string _marcaInstitucion, string _marcaOrganizacion)
        {
            Random rnd = new Random();
            string filename = ConvertirCaracteresInvalidos(TruncateTitulo(envio.Descripcion)) + "-" + envio.IdEnvio + rnd.Next(100, 9999);

            try
            {
                if (!Directory.Exists(temp_path))
                    Directory.CreateDirectory(temp_path);


                ZipFile zip = ZipFile.Create(temp_path + filename + ".zip");
                zip.BeginUpdate();

                foreach (Entities.MaterialDRMFrontEnd material in envio.Materiales)
                {
                    Byte[] _document = (new EnvioDRMManager()).GeneraPDFconMarcaAgua(envio.IdEnvio, material.IdMaterial, UserName, true, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion,  _marcaOrganizacion);
                    AgregarMaterial(zip, material.Titulo, _document);
                }

                foreach (Entities.MaterialDRMFrontEnd material in envio.MaterialAdjuntos)
                {
                    Byte[] _document = (new EnvioDRMManager()).GeneraPDFconMarcaAgua(envio.IdEnvio, material.IdMaterial, UserName, false, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion,  _marcaOrganizacion);
                    var titulo = material.Titulo.Split('.');
                    AgregarMaterial(zip, titulo[0], _document);
                }

                zip.CommitUpdate();
                zip.Close();

                return GetArchivo(temp_path + filename + ".zip");

            }
            catch (Exception ex)
            {
                throw ex;
            }
           
        }

     

        public string ConvertirCaracteresInvalidos(string directorio)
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
            
            
            for(var i=0;i<arrayCaracteresInvalidos.Length;i++)
            {
                if (fileName.Contains(arrayCaracteresInvalidos[i])) 
                {
                    fileName=fileName.Replace(arrayCaracteresInvalidos[i], arrayCaracteresReemplazo[i]);
                }
            }

            return fileName;

        }

        /// <summary>
        /// Dado un titulo, si el mismo supera el maximo permitido es truncado.
        /// </summary>
        /// <param name="titulo">Título del material a validar.</param>
        /// <returns>Titulo ingresado, si el mismo supera el maximo permitido es truncado.</returns>
        public string TruncateTitulo(string titulo)
        {
            if (titulo.Length > MAX_NAME_FILE)
                titulo = titulo.Remove(MAX_NAME_FILE) + "...";

            return titulo;
        }

        private FileStream GetArchivo(string descarga)
        {
            return File.OpenRead(descarga);
        }

        
    }
}
