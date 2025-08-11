using System;
using System.Configuration;
using System.IO;
using System.Text;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;

namespace Lumini_PDF_Encryptation
{
    public static class MarcaDeAgua
    {
        private static readonly string Fuente = ConfigurationSettings.AppSettings["MARCA_FONT"];
        //fuente en ems
        private static readonly int EmSize = Convert.ToInt32(ConfigurationSettings.AppSettings["MARCA_FONT_SIZE"]);

        /// <summary>
        /// Lee un archivo PDF de la ruta indicada. Agrega la marca de agua indicada al PDF. Lo guarda en el path de destino especificado.
        /// </summary>
        /// <param name="pathPdfOriginal">Ruta del archivo original a leer.</param>
        /// <param name="pathPdfDestino">Ruta donde se guardara el archivo con la marca de agua.</param>
        /// <param name="watermark">Marca de agua a agregar al PDF.</param>
        /// <param name="permAccesibilidad">Otorgar permisos de accesibilidad.</param>
        /// <param name="permAnotacion">Otorgar permisos de anotación en el documento.</param>
        /// <param name="permEnsambladoCont">Otorgar permisos de ensambrado de contenidos.</param>
        /// <param name="permExtraerCont">Otorgar permisos para extraer contenidos del documento.</param>
        /// <param name="permLLenadoForm">Otorgar permisos para rellenar o firmar el campo de formulario.</param>
        /// <param name="permImpresAltaCal">Otorgar permisos para imprimir en alta calidad.</param>
        /// <param name="permEdicion">Otorgar permisos para editar el documento.</param>
        /// <param name="permImpresion">Otorgar permisos para imprimir el documento.</param>
        /// <param name="passApertura">Contraseña de apertura del documento. Por default es nula.</param>
        /// <param name="passEdicion">Contraseña para editar el documento. Por default es nula.</param>
        public static void AgregarMarcaDeAgua(string pathPdfOriginal, string pathPdfDestino, string watermark,
            bool permAccesibilidad, bool permAnotacion, bool permEnsambladoCont, bool permExtraerCont,
            bool permLLenadoForm, bool permImpresAltaCal, bool permEdicion, bool permImpresion,
            string passEdicion, string passApertura)
        {
            try
            {
                // Abre el PDF existente
                var document = Open(pathPdfOriginal, passEdicion);

                //Obtiene las configuraciones de seguridad.
                var securitySettings = document.SecuritySettings;

                // Setting one of the passwords automatically sets the security level to PdfDocumentSecurityLevel.Encrypted128Bit.
                securitySettings.DocumentSecurityLevel = PdfDocumentSecurityLevel.Encrypted128Bit;

                //Seteo de contraseña de apertura si viene por parametro.
                if (!string.IsNullOrEmpty(passApertura))
                    securitySettings.UserPassword = passApertura;
                //Seteo de contraseña de modificacion si viene por parametro.
                if (!string.IsNullOrEmpty(passEdicion))
                    securitySettings.OwnerPassword = passEdicion;

                //Seteo de algunos aspctos de seguridad.
                securitySettings.PermitAccessibilityExtractContent = permAccesibilidad;
                securitySettings.PermitAnnotations = permAnotacion;
                securitySettings.PermitAssembleDocument = permEnsambladoCont;
                securitySettings.PermitExtractContent = permExtraerCont;
                securitySettings.PermitFormsFill = permLLenadoForm;
                securitySettings.PermitFullQualityPrint = permImpresAltaCal;
                securitySettings.PermitModifyDocument = permEdicion;
                securitySettings.PermitPrint = permImpresion;

                // Setea la versión de Adobe para que acepte las transparencias
                if (document.Version < 14)
                    document.Version = 14;

                // Crea un formato para pasarle al método que dibuja sobre el PDF, tiene algunos parámetros de estilo.
                var format = new XStringFormat { Alignment = XStringAlignment.Near, LineAlignment = XLineAlignment.Near };

                // El brush, o pincel, le da el color y la opacidad a la marca de agua, el primer parámetro es la opacidad, los otros 3 son el RGB para formar el color.
                var brush = new XSolidBrush(XColor.FromArgb(100, 0, 0, 0));

                //Loopea por cada página del documento
                for (var idx = 0; idx < document.Pages.Count; idx++)
                {
                    var page = document.Pages[idx];

                    // Instancia el elemento que dibujará sobre el PDF. Append escribe delante del contenido, prepend por detrás.
                    var gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
                    var tf = new XTextFormatter(gfx) { Alignment = XParagraphAlignment.Justify };

                    // Instancia una fuente para utilizarla en el pdf
                    XFont font;

                    var rect = ObtenerRect(gfx, watermark, out font, page, format, EmSize);

                    gfx.DrawRectangle(XBrushes.Transparent, rect);
                    tf.DrawString(watermark, font, brush, rect, format);
                }

                //Si existe el archivo en la carpeta de destino lo elimino.
                if (File.Exists(pathPdfDestino))
                    File.Delete(pathPdfDestino);
                //Guarda el documento
                document.Save(pathPdfDestino);
            }
            catch (Exception ex)
            {
                LogManager.Error("Lumini_PDF_Encryptation", "MarcaDeAgua", ex.Message + " - Path: " + pathPdfOriginal);
                throw new Exception("Error al agregar marca de agua al archivo indicado. Error: " + ex.Message, ex);
            }
        }

        public static byte[] AgregarMarcaSoloLectura(object documentoPDF, string watermark,
    bool permAccesibilidad, bool permAnotacion, bool permEnsambladoCont, bool permExtraerCont,
    bool permLLenadoForm, bool permImpresAltaCal, bool permEdicion, bool permImpresion, string passEdicion, string passApertura, string directorioDestino, string pathIese)
        {
            MemoryStream stream = new MemoryStream((byte[])documentoPDF);

            try
            {
                PdfDocument document;
                // Abre el PDF existente
                if (string.IsNullOrEmpty(pathIese))
                    document = ObtenerPDFMA(stream, passEdicion);
                else
                    document = Open(pathIese, passEdicion);

                //Obtiene las configuraciones de seguridad.
                var securitySettings = document.SecuritySettings;

                // Setting one of the passwords automatically sets the security level to PdfDocumentSecurityLevel.Encrypted128Bit.
                securitySettings.DocumentSecurityLevel = PdfDocumentSecurityLevel.Encrypted128Bit;

                //Seteo de contraseña de apertura si viene por parametro.
                if (!string.IsNullOrEmpty(passApertura))
                    securitySettings.UserPassword = passApertura;
                //Seteo de contraseña de modificacion si viene por parametro.
                if (!string.IsNullOrEmpty(passEdicion))
                    securitySettings.OwnerPassword = passEdicion;

                //Seteo de algunos aspctos de seguridad.
                securitySettings.PermitAccessibilityExtractContent = permAccesibilidad;
                securitySettings.PermitAnnotations = permAnotacion;
                securitySettings.PermitAssembleDocument = permEnsambladoCont;
                securitySettings.PermitExtractContent = permExtraerCont;
                securitySettings.PermitFormsFill = permLLenadoForm;
                securitySettings.PermitFullQualityPrint = permImpresAltaCal;
                securitySettings.PermitModifyDocument = permEdicion;
                securitySettings.PermitPrint = permImpresion;

                // Setea la versión de Adobe para que acepte las transparencias
                if (document.Version < 14)
                    document.Version = 14;

                // Crea un formato para pasarle al método que dibuja sobre el PDF, tiene algunos parámetros de estilo.
                var format = new XStringFormat { Alignment = XStringAlignment.Near, LineAlignment = XLineAlignment.Near };

                // El brush, o pincel, le da el color y la opacidad a la marca de agua, el primer parámetro es la opacidad, los otros 3 son el RGB para formar el color.
                var brush = new XSolidBrush(XColor.FromArgb(100, 0, 0, 0));

                //Loopea por cada página del documento
                for (var idx = 0; idx < document.Pages.Count; idx++)
                {
                    var page = document.Pages[idx];

                    // Instancia el elemento que dibujará sobre el PDF. Append escribe delante del contenido, prepend por detrás.
                    var gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
                    var tf = new XTextFormatter(gfx) { Alignment = XParagraphAlignment.Justify };

                    // Instancia una fuente para utilizarla en el pdf
                    XFont font;

                    var rect = ObtenerRect(gfx, watermark, out font, page, format, EmSize);

                    gfx.DrawRectangle(XBrushes.Transparent, rect);
                    tf.DrawString(watermark, font, brush, rect, format);
                }

                Guid nombreTemporal = Guid.NewGuid();
                string pathTemporal = directorioDestino + nombreTemporal + ".pdf";
                if (File.Exists(pathTemporal))
                    File.Delete(pathTemporal);

                document.Save(pathTemporal);

                FileStream fileStream = new FileStream(pathTemporal, FileMode.Open, FileAccess.Read);
                byte[] documento = new byte[fileStream.Length];
                int bytesRead = fileStream.Read(documento, 0, documento.Length);
                fileStream.Close();

                File.Delete(pathTemporal);

                return documento;
            }
            catch (Exception ex)
            {
                LogManager.Error("Lumini_PDF_Encryptation", "AgregarMarcaSoloLectura", ex.Message);
                throw new Exception("Error al agregar marca de agua al archivo indicado. Error: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// uses itextsharp 4.1.6 to convert any pdf to 1.4 compatible pdf, called instead of PdfReader.open
        /// </summary>
        static public PdfDocument Open(string pdfPath, string passEdicion)
        {
            PdfDocument outDoc;
            try
            {
                outDoc = PdfReader.Open(pdfPath);
            }
            catch (PdfReaderException exception)
            {
                var password = Encoding.ASCII.GetBytes(passEdicion);
                try
                {
                    //workaround if pdfsharp doesn't support this pdf
                    using (var fileStream = new FileStream(pdfPath, FileMode.Open, FileAccess.Read))
                    {
                        var len = (int)fileStream.Length;
                        var fileArray = new Byte[len];
                        fileStream.Read(fileArray, 0, len);
                        fileStream.Close();

                        var sourceStream = new MemoryStream(fileArray) { Position = 0 };
                        var outputStream = new MemoryStream();
                        var reader = new iTextSharp.text.pdf.PdfReader(sourceStream);
                        var pdfStamper = new iTextSharp.text.pdf.PdfStamper(reader, outputStream) { FormFlattening = true };

                        pdfStamper.Writer.SetPdfVersion(iTextSharp.text.pdf.PdfWriter.PDF_VERSION_1_4);
                        pdfStamper.Writer.CloseStream = false;
                        pdfStamper.Close();

                        outDoc = PdfReader.Open(outputStream, PdfDocumentOpenMode.Modify);
                    }
                }
                catch (Exception ex)
                {
                    //Si el archivo tiene password
                    var outputStream = new MemoryStream();
                    var reader = new iTextSharp.text.pdf.PdfReader(pdfPath, password);
                    var pdfStamper = new iTextSharp.text.pdf.PdfStamper(reader, outputStream) { FormFlattening = true };

                    pdfStamper.Writer.SetPdfVersion(iTextSharp.text.pdf.PdfWriter.PDF_VERSION_1_4);
                    pdfStamper.Writer.CloseStream = false;
                    pdfStamper.Close();

                    outDoc = PdfReader.Open(outputStream, PdfDocumentOpenMode.Modify);
                }
            }

            return outDoc;
        }

        static public PdfDocument ObtenerPDFMA(Stream pdf, string passEdicion)
        {
            PdfDocument outDoc;
            var password = Encoding.ASCII.GetBytes(passEdicion);

            try
            {
                var len = (int)pdf.Length;
                var fileArray = new Byte[len];
                pdf.Read(fileArray, 0, len);
                pdf.Close();

                var sourceStream = new MemoryStream(fileArray) { Position = 0 };
                var outputStream = new MemoryStream();
                var reader = new iTextSharp.text.pdf.PdfReader(sourceStream);
                var pdfStamper = new iTextSharp.text.pdf.PdfStamper(reader, outputStream) { FormFlattening = true };

                pdfStamper.Writer.SetPdfVersion(iTextSharp.text.pdf.PdfWriter.PDF_VERSION_1_4);
                pdfStamper.Writer.CloseStream = false;
                pdfStamper.Close();

                outDoc = PdfReader.Open(outputStream, PdfDocumentOpenMode.Modify);
                // outDoc = PdfReader.Open(pdf);
                string ret = "";
                if (!outDoc.CanSave(ref ret))
                {
                    //Si el archivo tiene password
                    outputStream = new MemoryStream();
                    reader = new iTextSharp.text.pdf.PdfReader(pdf, password);
                    pdfStamper = new iTextSharp.text.pdf.PdfStamper(reader, outputStream) { FormFlattening = true };

                    pdfStamper.Writer.SetPdfVersion(iTextSharp.text.pdf.PdfWriter.PDF_VERSION_1_4);
                    pdfStamper.Writer.CloseStream = false;
                    pdfStamper.Close();

                    outDoc = PdfReader.Open(outputStream, PdfDocumentOpenMode.Modify);
                }
            }
            catch (PdfReaderException exception)
            {
                try
                {
                    var len = (int)pdf.Length;
                    var fileArray = new Byte[len];
                    pdf.Read(fileArray, 0, len);
                    pdf.Close();

                    var sourceStream = new MemoryStream(fileArray) { Position = 0 };
                    var outputStream = new MemoryStream();
                    var reader = new iTextSharp.text.pdf.PdfReader(sourceStream);
                    var pdfStamper = new iTextSharp.text.pdf.PdfStamper(reader, outputStream) { FormFlattening = true };

                    pdfStamper.Writer.SetPdfVersion(iTextSharp.text.pdf.PdfWriter.PDF_VERSION_1_4);
                    pdfStamper.Writer.CloseStream = false;
                    pdfStamper.Close();

                    outDoc = PdfReader.Open(outputStream, PdfDocumentOpenMode.Modify);

                }
                catch (Exception ex)
                {
                    //Si el archivo tiene password
                    var outputStream = new MemoryStream();
                    var reader = new iTextSharp.text.pdf.PdfReader(pdf, password);
                    var pdfStamper = new iTextSharp.text.pdf.PdfStamper(reader, outputStream) { FormFlattening = true };

                    pdfStamper.Writer.SetPdfVersion(iTextSharp.text.pdf.PdfWriter.PDF_VERSION_1_4);
                    pdfStamper.Writer.CloseStream = false;
                    pdfStamper.Close();

                    outDoc = PdfReader.Open(outputStream, PdfDocumentOpenMode.Modify);
                }
            }
            return outDoc;
        }

        /// <summary>
        /// Obtiene las medidas del rectangulo donde se dibujara la marca de agua.
        /// </summary>
        static public XRect ObtenerRect(XGraphics gfx, string watermark, out XFont font, PdfPage page, XStringFormat format, int emSize)
        {
            font = new XFont(Fuente, EmSize, XFontStyle.Regular);
            var size = gfx.MeasureString(watermark, font, format);
            var pageWith = page.Width - 30;
            double rectHeight;
            double rectWith;
            double x;

            while (((size.Width / pageWith) > 1) && ((size.Height * 2) > 20))
            {
                emSize = emSize - 1;
                font = new XFont(Fuente, emSize, XFontStyle.Regular);
                size = gfx.MeasureString(watermark, font, format);
            }

            if ((size.Width / pageWith) > 1)
            {
                rectHeight = (size.Height * 2) + 1;
                rectWith = pageWith;
                x = 15;
            }
            else
            {
                rectHeight = size.Height + 2;
                var dif = pageWith - size.Width;
                rectWith = size.Width;
                x = 15 + (dif / 2);
            }

            return new XRect(x, 10, rectWith, rectHeight);
        }
    }
}
