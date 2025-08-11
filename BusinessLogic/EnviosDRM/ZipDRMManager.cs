using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using System.Threading;
using Lumini_PDF_Encryptation;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.Envios;


namespace Lumini.BusinessLogic.EnviosDRM
{
    public class ZipDRMManager
    {
        private string temp_path                    = System.Configuration.ConfigurationSettings.AppSettings["TEMP_PATH"];
        private string[] arrayCaracteresInvalidos   = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_INVALIDOS_ARCHIVO"].Split('|');
        private string[] arrayCaracteresReemplazo   = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_REEMPLAZO"].Split('|');


        public FileStream ZipearEnvio(EnvioDRM envio)
        {
            string _marcaIAE       = "Do not Copy";
            string _marcaGenerica  = "Do not Copy";

            Random rnd = new Random();
            string filename = ConvertirCaracteresInvalidos(envio.Descripcion) + "-" + envio.IdEnvio + rnd.Next(100, 9999);

            try
            {
                if (!Directory.Exists(temp_path))
                    Directory.CreateDirectory(temp_path);

                UsuarioDRM usuario = new UsuarioDRM() { Nombre = "|Nombre|", Apellido = "|Apellido|" };

               
                ZipFile zip = ZipFile.Create(temp_path + filename + ".zip");
                zip.BeginUpdate();

                foreach (MaterialDRM material in envio.Materiales)
                {
                    Byte[] _document = EnvioDRMManager.GeneraPDFconMarcaAgua(envio, material, usuario, false, _marcaIAE, _marcaGenerica);
                    AgregarMaterial(zip, material.Titulo, _document);
                }

                foreach (MaterialDRM material in envio.MaterialAdjuntos)
                {
                    Byte[] _document = EnvioDRMManager.GeneraPDFconMarcaAgua(envio, material, usuario, true, _marcaIAE, _marcaGenerica);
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


        private FileStream GetArchivo(string descarga)
        {
            return File.OpenRead(descarga);
        }

        private void AgregarMaterial(ZipFile zip, string material, Byte[] _document)
        {

            Random rnd = new Random();
            string filename = ConvertirCaracteresInvalidos(material) + rnd.Next(100, 9999);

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

    }
}
