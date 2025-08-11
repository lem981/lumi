using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using System.Threading;
using Lumini_PDF_Encryptation;
using System.Configuration;

namespace Lumini.BusinessLogic.Envios
{
    public class ZipManager
    {
        private string directorioOrigenIAE = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_ORIGEN_ENVIO"];
        private string directorioDestino = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_DESTINO_ENVIO"];
        private string directorioOrigenIESE = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE"];
        private readonly string _marcaGenerica = System.Configuration.ConfigurationSettings.AppSettings["MARCA_AGUA_PERSONALIZADA"];
        private readonly string _passApertura = System.Configuration.ConfigurationSettings.AppSettings["MARCA_PASS_OPEN"];
        private readonly string _passEdicion = System.Configuration.ConfigurationSettings.AppSettings["MARCA_PASS_EDIT"];
        private int MAX_NAME_FILE = 87;
        private int MAX_NAME_DIR = 112;

        public void EliminarCarpetaSiguiente(Envio envio)
        {
            string version = String.Empty;
            version = (envio.VersionCarpeta + 1).ToString();
            directorioDestino = directorioDestino + envio.IdEnvio + "_" + version + @"\";

            bool existeCarpetaSiguiente = Directory.Exists(directorioDestino);

            if (existeCarpetaSiguiente)
                Directory.Delete(directorioDestino, true);
        }

        public void Zipear(Envio envio)
        {
            string version = String.Empty;
            
            version = (envio.VersionCarpeta + 1).ToString();

            directorioDestino = directorioDestino + envio.IdEnvio + "_" + version + @"\";
            var dirInfo =  Directory.CreateDirectory(directorioDestino);
            Thread.Sleep(1000);

            GenerarMateriales(envio, false);
            ZipearMaterial(envio, false);         
            ZipearEnvio(envio, false);
            ZipearBloquesPorFecha(envio, false);
            ZipearBloques(envio, false);

            directorioDestino = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_DESTINO_ENVIO"] + envio.IdEnvio + "_" + version + "_CV" + @"\";
            Directory.CreateDirectory(directorioDestino);
            Thread.Sleep(1000);

            GenerarMateriales(envio, true);
            ZipearMaterial(envio, true);
            ZipearEnvio(envio, true);
            ZipearBloquesPorFecha(envio, true);
            ZipearBloques(envio, true);

            envio.VersionCarpeta++;
        }

        private void GenerarMateriales(Envio envio, bool agregaMaterialEnClase)
        {
            var materiales = envio.Bloques.SelectMany(b => b.Actividades.SelectMany(a => a.Materiales.Where(m => m.EnCarpeta || agregaMaterialEnClase)));
            var watermark = GetMarcaDeAgua(envio.Programa, envio.IdPrograma);

            foreach (var material in materiales)
            {
                var nombreMat = ConvertirCaracteresInvalidos(material.Codigo).Trim() + "_" + ConvertirCaracteresInvalidos(material.Titulo).Trim();

                if (EsMaterialEncriptado(material))
                {
                    if (material.Origen.Equals("IAE"))
                        ZipearMaterialEncriptado(material, directorioOrigenIAE, watermark, nombreMat);

                }
                else
                {
                    if (EsMaterialAdjuntado(material))
                    {
                        var origen = material.ReferenciaAlDocumento;
                        File.Copy(origen, directorioDestino + nombreMat + Path.GetExtension(material.ReferenciaAlDocumento),true);
                        AsignarPeso(origen, material);
                    }
                    else
                    {
                        if (EsUnLink(material))
                            GenerarLinkMaterial(material);
                        else
                            TraerDeLaBase(material);
                    }
                }
            }

            if (!String.IsNullOrEmpty(envio.MaterialExtracurricular.ReferenciaAlDocumento))
                File.Copy(envio.MaterialExtracurricular.ReferenciaAlDocumento,
                    directorioDestino +
                    ConvertirCaracteresInvalidos(Path.GetFileName(envio.MaterialExtracurricular.Nombre)));
        }

        private void ZipearMaterialEncriptado(Material material, string directorioOrigen, string watermark, string nombreMat)
        {
            var parthPdfOrigen = directorioOrigen + material.IdSiplac + ".pdf";
            var pathPdfDestino = directorioDestino + nombreMat + ".pdf";

            //Si no existe el archivo en el origen o ya esta en el destino.
            if (!File.Exists(parthPdfOrigen)) return;
            
            //Genero el documento con la marca de agua y los parametros de seguirdad necesarios.
            MarcaDeAgua.AgregarMarcaDeAgua(parthPdfOrigen, pathPdfDestino, watermark, true, true, false, false, true,
                true, false, true, _passEdicion, _passApertura);
            AsignarPeso(parthPdfOrigen, material);
        }

        private bool ExisteArchivoMaterial(Material material)
        {
            if(material.Origen.Equals("IAE"))
            {
                return  File.Exists(directorioOrigenIAE + material.IdSiplac + ".pdf") // existe el archivo en el origen
                        && !File.Exists(directorioDestino + ConvertirCaracteresInvalidos(material.Codigo).Trim() + "_" + ConvertirCaracteresInvalidos(material.Titulo).Trim() + ".pdf"); //existe el archivo en el destino
            }

            if (material.Origen.Equals("IESE"))
            {
                return File.Exists(directorioOrigenIESE + material.IdSiplac + ".pdf") // existe el archivo en el origen
                        && !File.Exists(directorioDestino + ConvertirCaracteresInvalidos(material.Codigo).Trim() + "_" + ConvertirCaracteresInvalidos(material.Titulo).Trim() + ".pdf"); //existe el archivo en el destino
            }

            return false;
           
        }

        private static bool EsMaterialAdjuntado(Material material)
        {
            return !String.IsNullOrEmpty(material.ReferenciaAlDocumento);
        }

        private static bool EsUnLink(Material material)
        {
            return !String.IsNullOrEmpty(material.LinkSingleClick);
        }

        private void AsignarPeso(string origen, Material material)
        {
            var propiedadesArchivo = new FileInfo(origen);
            material.Peso = propiedadesArchivo.Length;
        }

        private void AsignarPeso(string origen, Bloque bloque)
        {
            var propiedadesArchivo = new FileInfo(origen);
            bloque.Peso = propiedadesArchivo.Length;
        }

        private void TraerDeLaBase(Material material)
        {
            if (material.AdjuntoOriginal == null)
                return;
            var archivoBytes = new MaterialManager().GetAttachment(material.IdSiplac);

            if (archivoBytes == null)
                return;

            string origen = directorioDestino +ConvertirCaracteresInvalidos(material.Codigo).Trim()+"_"+ ConvertirCaracteresInvalidos(material.Titulo).Trim() + ".pdf";
            if (!File.Exists(origen))
                Thread.Sleep(2000);

            using (var archivo = File.Create(origen, archivoBytes.Length))
            {
                
                archivo.Write(archivoBytes, 0, archivoBytes.Length);
                archivo.Close();
            }

            AsignarPeso(origen, material);
        }

        private static bool EsMaterialEncriptado(Material material)
        {
            // es origen IAE y (caso o nota tecnica)
            if (material.TipoId.Equals(0))
                material.TipoId = new MaterialManager().GetTipoId(material.IdMaterial.ToString());
            return (material.Origen.Equals("IAE")) && (material.TipoId == 3 || material.TipoId == 4);
        }

        private string cambiarExtension(string nombreArchivo)
        {
            return ConvertirCaracteresInvalidos(Path.GetFileNameWithoutExtension(nombreArchivo).Trim() + ".pdf") ;
        }

        private void GenerarLinkMaterial(Material material)
        {
            string origen = (Path.Combine(directorioDestino, ConvertirCaracteresInvalidos(material.Codigo).Trim() + "_" + ConvertirCaracteresInvalidos(material.Titulo).Trim() + ".htm"));
            using (TextWriter tw = File.CreateText(origen))
            {
                
                tw.WriteLine("<!DOCTYPE HTML>");
                tw.WriteLine("<html lang=\"en-US\">");
                tw.WriteLine("<head>");
                tw.WriteLine("<meta charset=\"UTF-8\">");
                tw.WriteLine("<meta http-equiv=\"refresh\" content=\"1;url="+ material.LinkSingleClick +"\">");
                tw.WriteLine("<script type=\"text/javascript\">");
                tw.WriteLine(" window.location.href = \""+ material.LinkSingleClick +"\"");
                tw.WriteLine("</script>");
                tw.WriteLine("<title>Redirección Material Académico</title>");
                tw.WriteLine("</head>");
                tw.WriteLine("<body>");
                tw.WriteLine("Si su navegador no lo redirige automáticamente, siga el siguiente <a href='"+ material.LinkSingleClick +"'>link</a>");
                tw.WriteLine("</body>");
                tw.WriteLine("</html>");
                tw.Close();
            }
            AsignarPeso(origen, material);
        }

        private void ZipearBloquesPorFecha(Envio envio, bool agregaMaterialEnClase)
        {
            foreach (BloquePorFecha bloquePorFecha in envio.GetBloquesPorFecha().OrderBy(b => b.Header))
            {
                if (ContienMaterial(bloquePorFecha, agregaMaterialEnClase))
                {
                    string nombreBloqueFecha = GetFormatoFechaBloque(bloquePorFecha.Header);
                    ZipFile zip = ZipFile.Create(directorioDestino + nombreBloqueFecha + ".zip");
                    //string directorioZipActual = nombreBloqueFecha + @"\";

                    zip.BeginUpdate();

                    foreach (Bloque bloque in bloquePorFecha.Bloques)
                    {
                        if (ContienMaterial(bloque, agregaMaterialEnClase))
                            AgregarBloque(zip, bloque, String.Empty, agregaMaterialEnClase);
                    }

                    zip.CommitUpdate();
                    zip.Close();
                }
            }
        }

        private bool ContienMaterial(Bloque bloque, bool agregaMaterialEnClase)
        {
            foreach (Actividad actividad in bloque.Actividades)
                if (actividad.Materiales.Where(m=>m.EnCarpeta || agregaMaterialEnClase).Count() > 0)
                    return true;
            return false;
        
        }

        private bool ContienMaterial(BloquePorFecha bloquesPorFecha, bool agregaMaterialEnClase)
        {
            foreach (Bloque bloque in bloquesPorFecha.Bloques)
                if(ContienMaterial(bloque, agregaMaterialEnClase))
                    return true;
            return false;
        }

        private void ZipearBloques(Envio envio, bool agregaMaterialEnClase)
        {
            foreach (Bloque bloque in envio.Bloques)
            {
                if (ContienMaterial(bloque, agregaMaterialEnClase))
                {

                    string tituloArchivo = GetNombreTruncadoArchivoBloque(bloque, string.Empty);

                    string origen = directorioDestino + tituloArchivo + ".zip";
                    ZipFile zip = ZipFile.Create(origen);
                    zip.BeginUpdate();

                    AgregarMateriales(zip, bloque, String.Empty, agregaMaterialEnClase);

                    zip.CommitUpdate();
                    zip.Close();
                    AsignarPeso(origen, bloque);

                }
                else
                {
                    bloque.Peso = 0;
                }
            }
        }

        private string GetNombreTruncadoArchivoBloque(Bloque bloque, string directorioZipActual)
        {
            var tituloArchivo = String.IsNullOrEmpty(bloque.Materia) ? bloque.Area : bloque.Materia;
            var fecha = " " + bloque.Fecha.ToString("dd-MM-yyyy") + " " + bloque.Horario;

            if ((directorioZipActual + tituloArchivo + fecha).Length > MAX_NAME_DIR)
                tituloArchivo = tituloArchivo.Remove(53) + "...";
            return ConvertirCaracteresInvalidos(tituloArchivo + fecha);
        }

        private void ZipearMaterial(Envio envio, bool agregaMaterialEnClase)
        {
            foreach (Bloque bloque in envio.Bloques)
                foreach (Actividad actividad in bloque.Actividades)
                    foreach (Material material in actividad.Materiales)
                    {
                        if (material.EnCarpeta || agregaMaterialEnClase)
                        {
                            string origen = directorioDestino +ConvertirCaracteresInvalidos(material.Codigo).Trim()+"_"+ ConvertirCaracteresInvalidos(material.Titulo).Trim() + ".zip";
                            ZipFile zip = ZipFile.Create(origen);
                            zip.BeginUpdate();

                            AgregarMaterial(zip, material, String.Empty);

                            zip.CommitUpdate();
                            zip.Close();
                        }
                    }
            
        }
        
        private void ZipearEnvio(Envio envio, bool agregaMaterialEnClase)
        {
            int posicion = 0;
            ZipFile zip = ZipFile.Create(directorioDestino + "IAE.zip");
            zip.BeginUpdate();

            foreach (BloquePorFecha bloquePorFecha in envio.GetBloquesPorFecha().OrderBy(b => b.Header))
            {
                if (ContienMaterial(bloquePorFecha, agregaMaterialEnClase))
                {
                    string nombreBloqueFecha = (++posicion).ToString("00") + "__" + GetFormatoFechaBloque(bloquePorFecha.Header);

                    zip.AddDirectory(nombreBloqueFecha);
                    string directorioZipActual = nombreBloqueFecha + @"\";

                    foreach (Bloque bloque in bloquePorFecha.Bloques)
                    {
                        if (ContienMaterial(bloque, agregaMaterialEnClase))
                            AgregarBloque(zip, bloque, directorioZipActual, agregaMaterialEnClase);
                    }
                }

            }

            zip.CommitUpdate();
            zip.Close();
        }

        private void AgregarBloque(ZipFile zip, Bloque bloque, string directorioZipActual, bool agregaMaterialEnClase)
        {
            string tituloArchivo = ConvertirCaracteresInvalidos(GetNombreTruncadoArchivoBloque(bloque, directorioZipActual));




            directorioZipActual = directorioZipActual + @"\" + tituloArchivo;

            zip.AddDirectory(directorioZipActual);
            directorioZipActual += @"\";

            AgregarMateriales(zip, bloque, directorioZipActual, agregaMaterialEnClase);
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
            
            var arrayCaracteresInvalidos = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_INVALIDOS_ARCHIVO"].Split('|');
            var arrayCaracteresReemplazo= System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_REEMPLAZO"].Split('|');
            for(var i=0;i<arrayCaracteresInvalidos.Length;i++)
            {
                if (fileName.Contains(arrayCaracteresInvalidos[i])) 
                {
                    fileName=fileName.Replace(arrayCaracteresInvalidos[i], arrayCaracteresReemplazo[i]);
                }
            }

            return fileName;

        }

        private void AgregarMateriales(ZipFile zip, Bloque bloque, string directorioZipActual, bool agregaMaterialEnClase)
        {
            foreach (Actividad actividad in bloque.Actividades)
            {
                IList<string> lineas = new List<string>();
                foreach (Material material in actividad.Materiales)
                {
                    if (material.EnCarpeta || agregaMaterialEnClase)
                    {
                        AgregarMaterial(zip, material, directorioZipActual);
                    }
                }
            }
        }

        private void AgregarMaterial(ZipFile zip, Material material, string directorioZipActual) //OffPlugin:Comentado bool esOpn
        {
            string origen;
            string extension;
            var nombreMat = ConvertirCaracteresInvalidos(material.Codigo).Trim() + "_" + ConvertirCaracteresInvalidos(material.Titulo).Trim();

            if (EsMaterialEncriptado(material))
            {
                extension = ".pdf";
                origen = directorioDestino + nombreMat + extension;
            }
            else if (EsMaterialAdjuntado(material))
            {
                extension = Path.GetExtension(material.ReferenciaAlDocumento);
                origen = material.ReferenciaAlDocumento;
            }
            else if (EsUnLink(material))
            {
                extension = ".htm";
                origen = (Path.Combine(directorioDestino, nombreMat + extension));
            }
            else
            {
                extension = ".pdf";
                origen = directorioDestino + nombreMat + extension;
            }

            if (!File.Exists(origen)) {
                NotificacionManager.NotificarArchivoNoEncontrado(BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.MaterialAcademico, nombreMat + extension, material.IdEnvio.ToString()); 
                return;
            }

            var archivoDestino = ConvertirCaracteresInvalidos(material.Codigo).Trim() + "_" + ConvertirCaracteresInvalidos(material.Titulo).Trim();

            if (archivoDestino.Length > MAX_NAME_FILE)
                archivoDestino = archivoDestino.Remove(MAX_NAME_FILE) + "..." + extension;
            else
                archivoDestino = archivoDestino + extension;

            if (directorioZipActual.Length > MAX_NAME_DIR)
                directorioZipActual = directorioZipActual.Remove(MAX_NAME_DIR);

            zip.Add(origen, Path.Combine(directorioZipActual, archivoDestino));
        }

        private string GetFormatoFechaBloque(DateTime fecha)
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

        private string GetMarcaDeAgua(string programa, int idPrograma)
        {
            var fechasProg = new PacManager().FechaInicioFinPrograma(idPrograma);
            //Texto de la marca de agua
            var watermark = string.Format(_marcaGenerica, programa, fechasProg[0], fechasProg[1]);

            return watermark;
        }
    }
}
