using System;
using System.Globalization;
using System.Linq;
using System.IO;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using System.Collections.Generic;
using Aspose.Words;
using Aspose.Words.Tables;
using Aspose.Words.Drawing;
using System.Drawing;
using System.Configuration;
using Lumini.Interop.Exceptions;
namespace Lumini.Interop
{
    public class WordTools
    {
        const string templateComment = "templatedocumentoacademico";
        public static void AddHeaderToFooters(object idMaterialAcademico)
        {
            try
            {
                Lumini.BusinessEntities.MaterialAcademico _entity = (new MaterialAcademicoManager()).Get(int.Parse(idMaterialAcademico.ToString()));

                if (_entity.Documento == null)
                    return;

                License();
                Document doc = CreateWordDocumento(_entity.Documento);
                DocumentBuilder builder = new DocumentBuilder(doc);
                InsertHeaderToFooters(doc, builder, _entity);
                SaveMaterialAcademico(_entity, doc);
            }
            catch (TemplateException ex)
            {
                ex.Source = "Lumini";
                throw ex;
            }
            catch (Exception ex)
            {
                ex.Source = "Lumini";
                throw ex;
            }
        }
        public static void AddHeader(object idMaterialAcademico)
        {
            try
            {
                Lumini.BusinessEntities.MaterialAcademico _entity = (new MaterialAcademicoManager()).Get(int.Parse(idMaterialAcademico.ToString()));

                if (_entity.Documento == null)
                    return;

                License();
                Document doc = CreateWordDocumento(_entity.Documento);
                DocumentBuilder builder = new DocumentBuilder(doc);
                InsertHeader(doc, builder, _entity);
                SaveMaterialAcademico(_entity, doc);
            }
            catch (TemplateException ex)
            {
                ex.Source = "Lumini";
                throw ex;
            }
            catch (Exception ex)
            {
                ex.Source = "Lumini";
                throw ex;
            }
        }
        /// <summary>
        /// Convierte el archivo doc del material academico en pdf
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        public static void ConvertWordToPDF(object idMaterialAcademico)
        {
            try
            {
                var entity = (new MaterialAcademicoManager()).Get((int)idMaterialAcademico);
                if (entity.Documento == null)
                    return;

                var newIdWord = Guid.NewGuid();
                var filePathPdf = string.Format("{0}\\{1}.pdf", WebConfigEntity.GetValueByKay(KEYs.HEADER_FOOTERS_PATH), newIdWord);

                License();
                Document doc = CreateWordDocumento(entity.Documento);
                ConvertToPDF(doc, filePathPdf);
                SavePDFMaterialAcademico(entity, filePathPdf);
                CopiarPdfACarpetaDeEnvios(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error el generar el documento.") { Source = "Lumini" };
            }
        }
        public static void RecrearPDFsMaterialesIAE(int IdMaterialDesde, int IdMaterialHasta, ref List<int> materialesProcesados, ref List<string> materialesConError)
        {
            var om = new OrigenManejador();

            var _result = (from m in (new MaterialAcademicoManager()).GetList()
                           where ((m.IdTipoMaterial.ToString(CultureInfo.InvariantCulture).Equals(WebConfigEntity.GetValueByKay(KEYs.CASO_TIPO_MATERIAL_ID))) || ((m.IdTipoMaterial.ToString(CultureInfo.InvariantCulture).Equals(WebConfigEntity.GetValueByKay(KEYs.NOTA_TECNICA_TIPO_MATERIAL_ID)))))
                           && (om.IsOrigenIAE(m.IdOrigen))

                           && (m.Id >= IdMaterialDesde && m.Id <= IdMaterialHasta)
                           select m).ToList();

            foreach (MaterialAcademico m in _result)
            {
                try
                {
                    var man = new MaterialAcademicoManager();
                    var mat = man.Get(m.Id);
                    if (!mat.Activo)
                    {
                        continue;
                    }
                    if (mat.DocumentoPDF == null)
                    {
                        materialesConError.Add(m.Id.ToString() + ">>> " + "PDF NULL");
                        continue;
                    }

                    CopiarPDFsAcarpetaTemp(mat);
                    materialesProcesados.Add(mat.Id);
                }
                catch (Exception ex)
                {
                    materialesConError.Add(m.Id.ToString() + ">>> " + ex.Message);
                }
            }
        }
        /// <summary>
        /// Si el material es de origen IAE y es un caso o nota tecnica, copia el PDF en la carpeta a ser utilizada posteriormente en los envios.
        /// </summary>
        /// <param name="entity">Material académico</param>
        static void CopiarPdfACarpetaDeEnvios(MaterialAcademico entity)
        {
            if (!(new OrigenManejador()).IsOrigenIAE(entity.IdOrigen)
                            && (!entity.IdTipoMaterial.ToString(CultureInfo.InvariantCulture).Equals(WebConfigEntity.GetValueByKay(KEYs.CASO_TIPO_MATERIAL_ID))
                            || !entity.IdTipoMaterial.ToString(CultureInfo.InvariantCulture).Equals(WebConfigEntity.GetValueByKay(KEYs.NOTA_TECNICA_TIPO_MATERIAL_ID))))
                return;

            //Genero la ruta de salida del archivo para ser utilizado luego en la generación del envio.
            var pathDestino = string.Format("{0}\\{1}.pdf", WebConfigEntity.GetValueByKay(KEYs.MATERIAL_ORIGEN_ENVIO), entity.Id);

            //Copio el PDF generado en la carpeta de PDFs originales.
            try
            {
                //Si existe el archivo PDFOriginal lo elimino
                if (File.Exists(pathDestino))
                    File.Delete(pathDestino);

                //Grabo el pdf Original en el FileSystem para luego usarlo como base para Encriptar:
                var buffer = ((byte[])entity.DocumentoPDF);
                //Grabo el pdf Original en el FileSystem para luego usarlo.
                var fsPdf = new FileStream(pathDestino, FileMode.Create, FileAccess.ReadWrite);
                fsPdf.Write(buffer, 0, buffer.Length);
                fsPdf.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al copiar el PDF del material con Id: " + entity.Id + " a la carpeta: " + pathDestino + ". Error: " + ex.Message, ex);
            }
        }
        static void CopiarPDFsAcarpetaTemp(MaterialAcademico entity)
        {
            //Genero la ruta de salida del archivo para ser utilizado luego en la generación del envio.
            var pathDestino = string.Format("{0}\\{1}.pdf", WebConfigEntity.GetValueByKay(KEYs.MATERIAL_ORIGEN_ENVIO), entity.Id);

            //Copio el PDF generado en la carpeta de PDFs originales.
            try
            {
                //Si existe el archivo PDFOriginal lo elimino
                if (File.Exists(pathDestino))
                    File.Delete(pathDestino);

                //Grabo el pdf Original en el FileSystem para luego usarlo como base para Encriptar:
                var buffer = ((byte[])entity.DocumentoPDF);
                //Grabo el pdf Original en el FileSystem para luego usarlo.
                var fsPdf = new FileStream(pathDestino, FileMode.Create, FileAccess.ReadWrite);
                fsPdf.Write(buffer, 0, buffer.Length);
                fsPdf.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al copiar el PDF del material con Id: " + entity.Id + " a la carpeta: " + pathDestino + ". Error: " + ex.Message, ex);
            }
        }
        /// <summary>
        /// Creo objeto document para posteriormente trabajarlo
        /// </summary>
        /// <param name="filePath"></param>
        static Document CreateWordDocumento(object document)
        {
            //Creo el objeto document
            byte[] bits = new byte[((byte[])document).Length];
            bits = ((byte[])document);

            using (MemoryStream f = new MemoryStream(bits))
            {
                return new Document(f);
            }
        }
        public static void CleanAndWriteToHeaderTextBox(Document doc, string headerText)
        {
            foreach (Section section in doc.Sections)
            {
                foreach (HeaderFooter header in section.HeadersFooters)
                {
                    if (header.HeaderFooterType == HeaderFooterType.HeaderFirst || header.HeaderFooterType == HeaderFooterType.HeaderPrimary)
                    {
                        foreach (Shape shape in header.GetChildNodes(NodeType.Shape, true))
                        {
                            if (shape.ShapeType == ShapeType.TextBox)
                            {
                                string[] parts = headerText.Split('\n');
                                string firstPart = parts[0];
                                string secondPart = parts[1];
                                string newText = firstPart + Environment.NewLine + secondPart;
                                Run run = new Run(doc, newText);
                                run.Font.Color = ColorTranslator.FromHtml("#585858");
                                run.Font.Size = 9;
                                run.Font.Bold = false;
                                shape.FirstParagraph.Runs.Clear();
                                shape.FirstParagraph.Runs.Add(run);
                            }
                        }
                    }
                }
            }
        }
        public static void CleanAndWriteToFooterText(Document doc, string newText)
        {
            foreach (Section section in doc.Sections)
            {
                foreach (HeaderFooter header in section.HeadersFooters)
                {
                    if (header.HeaderFooterType == HeaderFooterType.FooterFirst)
                    {
                        FindAndWriteToCell(doc, header, newText);
                    }
                }
            }
        }

        private static void FindAndWriteToCell(Document doc, HeaderFooter header, string newText)
        {
            foreach (Table table in header.GetChildNodes(NodeType.Table, true))
            {
                foreach (Cell cell in table.FirstRow.Cells)
                {
                    foreach (Table nestedTable in cell.GetChildNodes(NodeType.Table, true))
                    {
                        FindAndWriteToCellInTable(doc, nestedTable, newText);
                    }
                }
            }
        }

        private static void FindAndWriteToCellInTable(Document doc, Table table, string newText)
        {
            if (!string.IsNullOrEmpty(newText))
            {
                Section firstSection = doc.Sections[0];
                firstSection.PageSetup.FooterDistance = ConvertInchesToPoints(0.4);

                Cell targetCell = table.Rows[0].Cells[0];

                if (targetCell.FirstParagraph == null)
                {
                    targetCell.Paragraphs.Add(new Paragraph(table.Document));
                }
                string[] parts = newText.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                string firstPart = parts[0];
                string secondPart = parts.Length == 2 ? parts[1] : "";
                targetCell.Paragraphs.Clear();
                Paragraph firstParagraph = new Paragraph(table.Document);
                Run firstRun = new Run(table.Document, firstPart);
                firstRun.Font.Color = ColorTranslator.FromHtml("#595959");
                firstRun.Font.Size = 9;
                firstRun.Font.Bold = false;
                firstParagraph.Runs.Add(firstRun);
                targetCell.Paragraphs.Add(firstParagraph);
                if (!string.IsNullOrEmpty(secondPart))
                {
                    Paragraph secondParagraph = new Paragraph(table.Document);
                    Run secondRun = new Run(table.Document, secondPart);
                    secondRun.Font.Color = ColorTranslator.FromHtml("#595959");
                    secondRun.Font.Size = 9;
                    secondRun.Font.Bold = false;
                    secondParagraph.Runs.Add(secondRun);
                    targetCell.Paragraphs.Add(secondParagraph);
                }
            }
        }

        private static double ConvertInchesToPoints(double inches)
        {
            return inches * 72.0;
        }

        public static bool HeaderHasTextBox(Document doc)
        {
            try
            {
                foreach (Section section in doc.Sections)
                {
                    foreach (HeaderFooter header in section.HeadersFooters)
                    {
                        if (header.HeaderFooterType == HeaderFooterType.HeaderFirst)
                        {
                            foreach (Paragraph paragraph in header.Paragraphs)
                            {
                                foreach (Node node in paragraph.GetChildNodes(NodeType.Shape, true))
                                {
                                    Shape shape = (Shape)node;
                                    if (shape.ShapeType == ShapeType.TextBox)
                                    {
                                        return true;

                                    }
                                }
                            }
                        }
                    }
                }
                throw new TemplateException();
            }
            catch (Exception ex)
            {
                throw new TemplateException($@"No se encontro el header correspondiente del template, Excepction: {ex.Message}");
            }
        }
        public static bool FooterHasTable(Document doc)
        {
            try
            {
                foreach (Section section in doc.Sections)
                {
                    foreach (HeaderFooter header in section.HeadersFooters)
                    {
                        if (header.HeaderFooterType == HeaderFooterType.FooterFirst)
                        {
                            if (FindTable(header))
                            {
                                return true;
                            }
                        }
                    }
                }
                throw new TemplateException();
            }
            catch (Exception ex)
            {
                throw new TemplateException($@"No se encontro el footer correspondiente del template, Excepction: {ex.Message}");
            }

        }
        private static bool FindTable(HeaderFooter header)
        {
            foreach (Table table in header.GetChildNodes(NodeType.Table, true))
            {
                foreach (Cell cell in table.FirstRow.Cells)
                {
                    foreach (Table nestedTable in cell.GetChildNodes(NodeType.Table, true))
                    {
                        if (FindCellInTable(nestedTable))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        private static bool FindCellInTable(Table table)
        {
            if (table != null && table.Rows.Count > 0 && table.Rows[0].Cells.Count > 0)
            {
                Cell targetCell = table.Rows[0].Cells[0];
                if (targetCell != null && targetCell.FirstParagraph != null)
                {
                    return true;
                }
            }
            return false;
        }
        private static bool VerifyComments(Document doc)
        {
            try
            {
                string label = doc.BuiltInDocumentProperties.Comments;
                if (!(label is null) && label.Equals(templateComment))
                    return true;
                throw new TemplateException();
            }
            catch (Exception ex)
            {
                throw new TemplateException($@"No se encontro el comentario del template, Excepction: {ex.Message}");
            }

        }
        static bool VerifyHeaderAndFooter(Document doc)
        {
            try
            {
                if (VerifyComments(doc) && HeaderHasTextBox(doc) && FooterHasTable(doc))
                {
                    return true;
                }
                return false;
            }
            catch (TemplateException ex)
            {
                throw;
            }

        }
        static bool VerifyHeader(Document doc)
        {
            try
            {
                if (VerifyComments(doc) && HeaderHasTextBox(doc))
                {
                    return true;
                }
                return false;
            }
            catch (TemplateException ex)
            {
                throw;
            }
        }
        /// <summary>
        /// Agrego los encabezados y pies de pagina al documento
        /// </summary>
        /// <param name="idDocumento"></param>
        static void InsertHeaderToFooters(Document doc, DocumentBuilder builder, MaterialAcademico entity)
        {
            string HeaderFirstPageText = GetHeaderText(entity);
            string FootersPageText = string.Empty;
            int Ancho = 2;

            var _result = from s in System.Configuration.ConfigurationSettings.AppSettings["NO_GENERA_FOOTERS"].Split(char.Parse("|"))
                          where s.Equals(entity.IdTipoMaterial.ToString())
                          select s;

            if (!_result.Any())
                Mapping.MappingFooters(entity, out FootersPageText);

            try
            {
                if (VerifyHeaderAndFooter(doc))
                {
                    CleanAndWriteToHeaderTextBox(doc, HeaderFirstPageText);
                    CleanAndWriteToFooterText(doc, FootersPageText);
                }
                else
                {
                    throw new TemplateException();
                }
            }
            catch (TemplateException ex)
            {
                throw ex;
            }
            catch (NullReferenceException ex)
            {
                throw new TemplateException();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void License()
        {

            string licenseFileName = Path.Combine(ConfigurationSettings.AppSettings["LICENSE_PATH"].ToString());
            License license = new License();

            license.SetLicense(licenseFileName);
        }

        static void InsertHeader(Document doc, DocumentBuilder builder, MaterialAcademico entity)
        {
            string HeaderFirstPageText = GetHeaderText(entity);
            int Ancho = 20;
            string _imagePage = WebConfigEntity.GetValueByKay(KEYs.HEADER_IMAGE_PATH);
            string _imagePage2 = WebConfigEntity.GetValueByKay(KEYs.HEADER_IMAGE_PATH2);

            try
            {
                HeaderFooter primaryHeader = doc.FirstSection.HeadersFooters[HeaderFooterType.HeaderFirst];
                Table tabla = (Table)primaryHeader.GetChild(NodeType.Table, 0, true);
                if (VerifyHeader(doc))
                {
                    CleanAndWriteToHeaderTextBox(doc, HeaderFirstPageText);
                }
                else
                {
                    throw new TemplateException();
                }
            }
            catch (NullReferenceException ex)
            {
                throw new TemplateException();
            }
            catch (TemplateException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Guardo el material academico con el nuevo documento
        /// </summary>
        /// <param name="Ma"></param>
        static void SaveMaterialAcademico(MaterialAcademico entity, Document doc)
        {
            MemoryStream memoryStream = new MemoryStream();
            doc.Save(memoryStream, SaveFormat.Doc);
            byte[] _buffer = memoryStream.ToArray();
            entity.Documento = _buffer;
            (new MaterialAcademicoManager()).Update(entity, "LUMINI_INTEROP", "LUMINI_INTEROP");
        }

        /// <summary>
        /// Guardo el material academico con el nuevo documento
        /// </summary>
        /// <param name="Ma"></param>
        static void SavePDFMaterialAcademico(MaterialAcademico entity, object filePathPdf)
        {
            using (var fileDoc = new FileStream(filePathPdf.ToString(), FileMode.Open, FileAccess.ReadWrite))
            {
                var buffer = new byte[fileDoc.Length];
                fileDoc.Read(buffer, 0, (buffer.Length));
                fileDoc.Close();
                entity.DocumentoPDF = buffer;
            }
            (new MaterialAcademicoManager()).Update(entity, "LUMINI_INTEROP", "LUMINI_INTEROP");
        }

        /// <summary>
        /// Conviero el Word a pdf
        /// </summary>
        /// <param name="filePathWord"></param>
        /// <param name="filePathPDF"></param>
        static void ConvertToPDF(Document doc, object filePathPDF)
        {
            try
            {
                doc.Save(filePathPDF.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static string GetHeaderText(MaterialAcademico entity)
        {
            var isbn = string.Empty;

            if (string.IsNullOrEmpty(entity.ISBN))
                switch (entity.IdIdioma)
                {
                    case 1:
                        isbn = "Material en proceso de publicación";
                        break;
                    case 2:
                        isbn = "Material being published";
                        break;
                    case 3:
                        isbn = "Material em processo de publicação";
                        break;
                }
            else
                isbn = entity.ISBN;

            return string.Format("{0}\n{1}", entity.Codigo, isbn);
        }
    }
}