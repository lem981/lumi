using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessEntities.SincroCampus;
using Lumini.DataAccess.Envios;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;

namespace Lumini.BusinessLogic.Envios
{
    public static class SincroCampusManager
    {
        private static readonly SincroCampusDataAccess DataAccess = new SincroCampusDataAccess();
        private const int MaxNameDir = 112;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <returns></returns>
        public static EnvioSincroCampus GetEnvio(int idPrograma, int idModulo)
        {
            var envios = DataAccess.GetEnvios(idPrograma, idModulo, null);

            if (envios != null && envios.Any())
                return envios.First();

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <param name="idMateria"></param>
        /// <returns></returns>
        public static bool ExistenEnvios(int idPrograma, int? idModulo, int? idMateria)
        {
            var envios = DataAccess.GetEnvios(idPrograma, idModulo, idMateria);

            return envios.Any();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <param name="idMateria"></param>
        /// <returns></returns>
        public static bool ExisteEnvioEnviado(int idPrograma, int idModulo, int? idMateria)
        {
            var envios = DataAccess.GetEnvios(idPrograma, idModulo, idMateria);

            if (envios != null && envios.Any())
                return envios.First().IdEstado == 7;

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <param name="idMateria"></param>
        /// <returns></returns>
        public static BloqueListaSincroCampus GetBloqueLista(int idPrograma, int idModulo, int idMateria)
        {
            var fechaPrimerBloque = new DateTime();
            var fechaUltimoBloque = new DateTime();
            var matExtra = string.Empty;
            var linkOneDrive = string.Empty;
            new BloqueFrontEndDataAccess().GetFechasBloques(idPrograma, idModulo, idMateria, ref fechaPrimerBloque, ref fechaUltimoBloque, ref matExtra, ref linkOneDrive);
            var bloques = LlenarBloques(DataAccess.GetBloques(idPrograma, idModulo, idMateria));

            var bloqueLista = new BloqueListaSincroCampus
            {
                Bloques = bloques,
                FechaInicial = fechaPrimerBloque,
                FechaFinal = fechaUltimoBloque,
                MaterialExtracurricular = string.IsNullOrEmpty(matExtra) ? string.Empty : matExtra
            };

            var bloqueX = bloques.FirstOrDefault();

            if (bloqueX != null)
            {
                bloqueLista.LinkMaterialExtracurricular = GetLinkMaterialExtracurricular(bloqueX.IdEnvio,
                    bloqueX.VersionCarpeta, matExtra, idPrograma);
            }

            return bloqueLista;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idEnvio"></param>
        /// <param name="idBloque"></param>
        /// <param name="version"></param>
        /// <param name="tituloArchivo"></param>
        /// <returns></returns>
        public static int[] GetZipBloque(int idEnvio, int idBloque, string version, out string tituloArchivo)
        {
            var bloque = new BloqueManager().Get(idEnvio, idBloque);
            tituloArchivo = GetNombreTruncadoArchivoBloque(bloque, string.Empty);
            var fileName = idEnvio + "_" + version + "\\" + tituloArchivo;
            return GetBytesArchivo(fileName, "zip");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <returns></returns>
        public static IList<MateriaSincroCampus> GetMateriasPorModulo(int idPrograma, int idModulo)
        {
            return DataAccess.GetMaterias(idPrograma, idModulo);
        } 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <param name="materia"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        public static IList<BloqueSincroCampus> GetBloquesPorMateria(int idPrograma, int idModulo, string materia, string area)
        {
            return LlenarBloques(DataAccess.GetBloques(idPrograma, idModulo, materia, area));
        }


        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <returns></returns>
        public static byte[] GetPDFHorarioModulo(int idPrograma, int idModulo)
        {
            byte[] bytes = new byte[0];
            bytes = CrearPDFHorarioModulo(idPrograma,  idModulo);
            return bytes;
        } 


         /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <returns></returns>
        public static byte[] CrearPDFHorarioModulo(int idPrograma, int idModulo)
        {
            Document document = new Document(PageSize.A4, 20f, 20f, 20f, 20f);

            MemoryStream ms = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, ms);
            
            // Abrimos el archivo
            document.Open();

            BaseColor b = new BaseColor(90, 90, 90);
            Font myFont = FontFactory.GetFont("Arial", 6, Font.NORMAL);
            Font myFontBold = FontFactory.GetFont("Arial", 6, Font.BOLD, b);
            Font myFontGray = FontFactory.GetFont("Arial", 6, Font.NORMAL, b);
            Font myFontProf = FontFactory.GetFont("Arial", 5, Font.NORMAL, b);
            b = new BaseColor(91, 149, 104);
            Font myFontGreen = FontFactory.GetFont("Arial", 6, Font.BOLD, b);
            b = new BaseColor(90, 90, 90);
            Font myFontTitulo = FontFactory.GetFont("Arial", 12, Font.NORMAL, b);
            Font myFontSutitulo = FontFactory.GetFont("Arial", 10, Font.NORMAL, b);
            b = new BaseColor(66, 139, 202);
            Font myFontBlue = FontFactory.GetFont("Arial", 6, Font.NORMAL, b);


            PdfPTable table = new PdfPTable(new float[] { 150f, 500f });

            #region Header

            Image myImage = Image.GetInstance(ConfigurationSettings.AppSettings["iae_logo"].ToString());
            myImage.ScaleAbsolute(100f, 100f);
            PdfPCell cell = new PdfPCell(myImage);
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.Border = Rectangle.NO_BORDER;
            table.AddCell(cell);

            Envio envio = EnvioManager.GetEnvioByProgramaModulo(idPrograma, idModulo);

            string line1 = envio.Programa.ToUpper() + "\n\n";
            string line2 = envio.Modulo + "\n";

            Paragraph p1 = new Paragraph();
            Phrase ph1 = new Phrase(line1, myFontTitulo);
            Phrase ph2 = new Phrase(line2, myFontSutitulo);

            p1.Add(ph1);
            p1.Add(ph2);

            PdfPCell cell1 = new PdfPCell(p1);
            cell1.HorizontalAlignment = Element.ALIGN_CENTER;
            cell1.Border = Rectangle.NO_BORDER;
            cell1.BorderColor = BaseColor.GRAY;
            cell1.PaddingTop = 50f;
            table.AddCell(cell1);

            #endregion

            #region body

            PdfPTable table2 = new PdfPTable(new float[] { 200f, 400f });
            table2.TotalWidth = 100;

            BloqueListaFrontEnd bloques = new BloqueFrontEndManager().GetListado(idPrograma, idModulo, -1, "es-AR");

            var groupbyFecha = bloques.Bloques.OrderBy(ba => ba.Fecha).ThenBy(ba => ba.Turno).GroupBy(bl => bl.Fecha);

            foreach (var bf in groupbyFecha)
            {
                foreach (var bloque in bf)
                {
                    string line3 = String.Empty;
                    string line4 = String.Empty;
                    string line5 = String.Empty;
                    string line6 = String.Empty;

                    line1 = bloque.Materia + "\n\n";
                    line2 = bloque.Titulo + "\n\n";

                    if (bloque.ModificacionesBloque.Any(m => m.TipoCambio.Equals(Lumini.BusinessEntities.Envios.ModificacionBloque.TipoCambioEnum.Horario)))
                    {
                        line3 = bloque.Fecha.ToString("dddd d/MM").ToUpperInvariant() + "\n";
                        line4 = bloque.Horario + "\n\n";
                    }
                    else
                    {
                        line3 = bloque.Fecha.ToString("dddd d/MM").ToUpperInvariant() + "\n\n";
                        line4 = bloque.Horario + "\n\n";
                    }

                    if (bloque.Profesores.Count > 0)
                    {
                        var profesores = bloque.Profesores.OrderBy(prof => prof.Apellido).ThenBy(prof => prof.FechaAlta).GroupBy(pr => new { pr.Nombre, pr.Apellido, pr.Titulo }).Select(g => g.First());
                        foreach (var p in profesores.Take(3))
                        {
                            if (!string.IsNullOrEmpty(p.Titulo))
                                line6 += p.Titulo.Trim() + " ";

                            line6 += p.Nombre.Trim() + " " + p.Apellido.Trim() + "\n";
                        }

                        if (profesores.Count() > 3)
                        {
                            line6 = "...";
                        }

                        line6 += "\n";
                    }

                    line5 = bloque.Aula.Replace("EDIFICIO", "EDIF.").Trim() + "\n";


                    Paragraph p2 = new Paragraph();
                    Phrase ph3 = new Phrase(line1, myFontBold);
                    Phrase ph4 = new Phrase(line2, myFontGray);
                    Phrase ph5 = new Phrase(line3, myFontGreen);
                    Phrase ph6 = new Phrase(line4, myFontGreen);
                    Phrase ph7 = new Phrase(line5, myFontGreen);
                    Phrase ph8 = new Phrase(line6, myFontProf);

                    p2.Add(ph3);
                    p2.Add(ph4);
                    p2.Add(ph5);
                    p2.Add(ph6);
                    p2.Add(ph8);
                    p2.Add(ph7);

                    PdfPCell cell2 = new PdfPCell(p2);
                    cell2.HorizontalAlignment = Element.ALIGN_LEFT;
                    cell2.Border = Rectangle.NO_BORDER;
                    cell2.BorderColor = BaseColor.GRAY;
                    cell2.PaddingBottom = 20f;
                    table2.AddCell(cell2);

                    PdfPTable table3 = new PdfPTable(new float[] { 150f, 150f, 200f });
                    table3.TotalWidth = 100;


                    b = new BaseColor(184, 184, 184);
                    PdfPCell cell3 = new PdfPCell();
                    cell3.HorizontalAlignment = Element.ALIGN_LEFT;
                    cell3.Border = Rectangle.TOP_BORDER;
                    cell3.BorderColor = b;
                    table3.AddCell(cell3);

                    PdfPCell cell4 = new PdfPCell();
                    cell4.HorizontalAlignment = Element.ALIGN_LEFT;
                    cell4.Border = Rectangle.TOP_BORDER;
                    cell4.BorderColor = b;
                    cell4.Colspan = 2;
                    table3.AddCell(cell4);

                    foreach (var a in bloque.Actividades)
                    {
                        b = new BaseColor(184, 184, 184);
                        PdfPCell cellh = new PdfPCell(new Phrase(a.Horario, myFont));
                        cellh.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellh.Border = Rectangle.NO_BORDER;
                        cellh.BorderColor = b;
                        table3.AddCell(cellh);

                        PdfPCell cellt = new PdfPCell(new Phrase(a.Titulo, myFont));
                        cellt.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellt.Border = Rectangle.NO_BORDER;
                        cellt.BorderColor = b;
                        cellt.Colspan = 2;
                        table3.AddCell(cellt);


                        foreach (var m in a.Materiales)
                        {
                            /*sub*/
                            var comentario = string.IsNullOrEmpty(m.Comentario) ? string.Empty : " (" + m.Comentario + ")";
                            var tituloMaterial = m.EnCarpeta ? m.Titulo : m.Titulo + " (SE ENTREGA EN CLASE)";

                            tituloMaterial = tituloMaterial + comentario;

                            PdfPCell cell5 = new PdfPCell(new Phrase(m.Tipo, myFontGray));
                            cell5.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell5.Border = Rectangle.NO_BORDER;
                            cell5.BorderColor = BaseColor.GRAY;
                            table3.AddCell(cell5);

                            PdfPCell cell7 = new PdfPCell(new Phrase(m.Codigo, myFontGray));
                            cell7.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell7.Border = Rectangle.NO_BORDER;
                            cell7.BorderColor = BaseColor.GRAY;
                            table3.AddCell(cell7);

                            PdfPCell cell6 = new PdfPCell(new Phrase(tituloMaterial, myFontBlue));
                            cell6.HorizontalAlignment = Element.ALIGN_LEFT;
                            cell6.Border = Rectangle.NO_BORDER;
                            cell6.BorderColor = BaseColor.GRAY;
                            cell6.Colspan = 2;
                            table3.AddCell(cell6);

                        }

                    }

                    PdfPCell celln = new PdfPCell(table3);
                    celln.Border = Rectangle.NO_BORDER;
                    celln.BorderColor = BaseColor.GRAY;

                    table2.AddCell(celln);
                }

            }

            document.Add(table);
            document.Add(new Paragraph("\n\n"));
            document.Add(table2);


            #endregion

            //footer
            PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            PdfPCell cellfoot;
            tabFot.TotalWidth = 300F;
            cellfoot = new PdfPCell(new Phrase("Horario sujeto a modificaciones que deberán ser validadas en el Campus Virtual.", myFont));
            cellfoot.Border = Rectangle.NO_BORDER;
            cellfoot.BorderColor = BaseColor.GRAY;
            tabFot.AddCell(cellfoot);
            tabFot.WriteSelectedRows(0, -1, 200, document.Bottom, writer.DirectContent);

            document.Close();
            writer.Close();

            byte[] bytes = ms.GetBuffer();

            return bytes;
        }

        #region Métodos Privados
        private static string GetLinkMaterialExtracurricular(int idEnvio, int version, string materialExtracurricular, int programaId)
        {
            var tituloMaterial = ConvertirCaracteresInvalidos(materialExtracurricular);
            var parametros = string.Format("linkParams={0}%7C{1}%7C{2}%7C{3}", idEnvio, version, programaId, tituloMaterial);
            return parametros;
        }

        private static string GetNombreTruncadoArchivoBloque(Bloque bloque, string directorioZipActual)
        {
            var tituloArchivo = string.IsNullOrEmpty(bloque.Materia) ? bloque.Area : bloque.Materia;
            var fecha =string.Format(" {0} {1}", bloque.Fecha.ToString("dd-MM-yyyy"), bloque.Horario);

            if ((directorioZipActual + tituloArchivo + fecha).Length > MaxNameDir)
                tituloArchivo = tituloArchivo.Remove(53) + "...";
            return ConvertirCaracteresInvalidos(tituloArchivo + fecha);
        }

        private static string ConvertirCaracteresInvalidos(string directorio)
        {
            var builder = new StringBuilder();
            var invalid = Path.GetInvalidFileNameChars();

            foreach (var cur in directorio.Where(cur => !invalid.Contains(cur)))
                builder.Append(cur);

            var fileName = builder.ToString();
            var arrayCaracteresInvalidos = ConfigurationSettings.AppSettings["CARACTERES_INVALIDOS_ARCHIVO"].Split('|');
            var arrayCaracteresReemplazo = ConfigurationSettings.AppSettings["CARACTERES_REEMPLAZO"].Split('|');

            for (var i = 0; i < arrayCaracteresInvalidos.Length; i++)
            {
                if (fileName.Contains(arrayCaracteresInvalidos[i]))
                    fileName = fileName.Replace(arrayCaracteresInvalidos[i], arrayCaracteresReemplazo[i]);
            }

            return fileName;
        }

        private static int[] GetBytesArchivo(string fileName, string fileExtension)
        {
            var filePath = string.Format("{0}{1}.{2}", ConfigurationSettings.AppSettings["PATH_ZIP"] , fileName, fileExtension);
            var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var zipData = new byte[fs.Length];

            fs.Read(zipData, 0, Convert.ToInt32(fs.Length));
            fs.Close();

            return zipData.Select(b => (int)b).ToArray();
        }

        private static IList<BloqueSincroCampus> LlenarBloques(IList<BloqueSincroCampus> bloques)
        {
            var bloquesResult = new List<BloqueSincroCampus>();
            foreach (var bloque in bloques.OrderBy(x => x.Fecha).ThenBy(y => y.Turno))
            {
                var actividades = DataAccess.GetActividades(bloque.IdEnvio, bloque.IdBloque);

                foreach (var actividad in actividades)
                {
                    actividad.Profesores = DataAccess.GetProfesores(bloque.IdEnvio, bloque.IdBloque, actividad.IdActividad);
                    var materiales = DataAccess.GetMateriales(bloque.IdBloque, actividad.IdActividad);

                    foreach (var material in materiales)
                    {
                        //material.Titulo = ConvertirCaracteresInvalidos(material.Titulo);
                        material.Codigo = ConvertirCaracteresInvalidos(material.Codigo);
                        material.TituloArchivo = string.Format("{0}_{1}", ConvertirCaracteresInvalidos(material.Codigo).Trim(), ConvertirCaracteresInvalidos(material.Titulo).Trim());

                        if (string.IsNullOrEmpty(material.LinkSingleClick))
                            material.PathArchivo = string.Format("{0}_{1}_CV//{2}.pdf", bloque.IdEnvio, bloque.VersionCarpeta, material.TituloArchivo);
                    }

                    actividad.Materiales = materiales;
                }

                bloque.Actividades = actividades;
                bloque.ModificacionesBloque = DataAccess.GetList(bloque.IdBloque, bloque.IdEnvio);

                bloquesResult.Add(bloque);
            }

            return bloquesResult;
        }

        private static bool EsMaterialEncriptado(MaterialSincroCampus material)
        {
            // es origen IAE y (caso o nota tecnica)
            return (material.Origen.Equals("IAE") || material.Origen.Equals("IESE")) && (material.Tipo.ToLower() == "caso" || material.Tipo.ToLower() == "nota técnica");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <returns></returns>
        public static MaterialExtracurricularSincroCampus GetMaterialExtracurricularPorModulo(int idPrograma, int idModulo)
        {
            return DataAccess.GetMaterialExtracurricularPorModulo(idPrograma, idModulo);
        } 

        #endregion
    }
}
