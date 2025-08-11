using System;
using System.Configuration;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Lumini_PDF_Encryptation
{
    public class Watermark
    {
        public byte[] AddWaterMarkOPN(object buffer)
        {
            return AddWaterMarkIni(buffer, true, String.Empty, 0);
        }

        public byte[] AddWaterMark(object buffer)
        {
            return AddWaterMarkIni(buffer, false, String.Empty, 0);
        }

        public byte[] AddWaterMarkHeader(object buffer, string _MarcaAgua)
        {
            return AddWaterMarkIni(buffer, false, _MarcaAgua, 1);
        }

        public byte[] AddWaterMarkLeft(object buffer, string _MarcaAgua)
        {
            return AddWaterMarkIni(buffer, false, _MarcaAgua, 2);
        }

       
        public byte[] AddWaterMarkBody(object buffer, string _MarcaAgua)
        {
            return AddWaterMarkIni(buffer, false, _MarcaAgua, 0);
        }

        private byte[] AddWaterMarkIni(object buffer, bool isOPN, string _MarcaAgua, int isWaterMark)
        {
            string _tempFileName = string.Format("{0}\\{1}.pdf", ConfigurationSettings.AppSettings["TEMP_PATH"], Guid.NewGuid().ToString());
            byte[] _buffer = new byte[((byte[])buffer).Length];
            _buffer = ((byte[])buffer);

            PdfReader reader = new PdfReader(_buffer);
            FileStream fs = null;
            PdfStamper stamp = null;
            Document document = null;

            try
            {
                document = new Document();
                string outputPdf = _tempFileName;

                fs = new FileStream(outputPdf, FileMode.CreateNew, FileAccess.Write);
                stamp = new PdfStamper(reader, fs);

                BaseFont bf = BaseFont.CreateFont(ConfigurationSettings.AppSettings["WATERMARCK_FONT_PATH"], BaseFont.CP1250, true);

                PdfGState gs = new PdfGState();

                gs.FillOpacity = 0.35F;
                gs.StrokeOpacity = 0.35F;


                if (_MarcaAgua == String.Empty)
                    _MarcaAgua = ConfigurationSettings.AppSettings["WATERMARCK_TEXT"];

                for (int nPag = 1; nPag <= reader.NumberOfPages; nPag++)
                {
                    Rectangle tamPagina = reader.GetPageSize(nPag);
                    PdfContentByte over = stamp.GetOverContent(nPag);
                    over.BeginText();

                    if (isWaterMark == 1)//header
                        WriteTextToDocumentHeader(bf, tamPagina, over, gs, _MarcaAgua);
                    else if (isWaterMark == 2)//left
                        WriteTextToDocumentLeft(bf, tamPagina, over, gs, _MarcaAgua);
                    else //body
                        WriteTextToDocument(bf, tamPagina, over, gs, _MarcaAgua, isOPN);

                    over.EndText();

                }


            }

            finally
            {

                // Garantizamos que aunque falle se cierran los objetos

                // alternativa:usar using

                reader.Close();

                if (stamp != null) stamp.Close();

                if (fs != null) fs.Close();

                if (document != null) document.Close();

            }

            //open pdf temp
            byte[] _rbuffer;
            FileStream _fileDoc = new FileStream(_tempFileName, FileMode.Open, FileAccess.ReadWrite);
            _rbuffer = new byte[_fileDoc.Length];
            _fileDoc.Read(_rbuffer, 0, (_rbuffer.Length));
            _fileDoc.Close();


            //eliminar pdfTemp
            if (File.Exists(_tempFileName))
                File.Delete(_tempFileName);

            return _rbuffer;

        }

        private void WriteTextToDocument(BaseFont bf, Rectangle tamPagina, PdfContentByte over, PdfGState gs, string texto, bool isOPN)
        {

            float _fSize = (isOPN)? int.Parse(System.Configuration.ConfigurationSettings.AppSettings["fsizeOPN"]):40;
            int _procValue = (isOPN) ? int.Parse(System.Configuration.ConfigurationSettings.AppSettings["porcOPN"]) : 85;
            int _topDistant = (isOPN) ? int.Parse(System.Configuration.ConfigurationSettings.AppSettings["TopOPN"]) : 100;
            over.SetGState(gs);
            over.SetRGBColorFill(150, 150, 150);
            over.SetTextRenderingMode(PdfContentByte.TEXT_RENDER_MODE_FILL);
            over.SetFontAndSize(bf, _fSize);

            Single anchoDiag = (Single)Math.Sqrt(Math.Pow((tamPagina.Height - 120), 2) + Math.Pow((tamPagina.Width - 60), 2));
            Single porc = (Single)_procValue * (anchoDiag / bf.GetWidthPoint(texto, _fSize));
            over.SetHorizontalScaling(porc);
            double angPage = (-1) * Math.Atan((tamPagina.Height - 60) / (tamPagina.Width - 60));

            over.SetTextMatrix((float)Math.Cos(angPage), (float)Math.Sin(angPage), (float)((-1F) * Math.Sin(angPage)), (float)Math.Cos(angPage), 80F, (float)tamPagina.Height - _topDistant);
            over.ShowText(texto);
            
        }

        private void WriteTextToDocumentHeader(BaseFont bf, Rectangle tamPagina, PdfContentByte over, PdfGState gs, string texto)
        {
            float _fSize = 10;
            int _procValue = 58;
            
            int _topDistant = 20;
            over.SetGState(gs);
            over.SetRGBColorFill(0, 0, 0);
            over.SetTextRenderingMode(PdfContentByte.TEXT_RENDER_MODE_FILL);
            over.SetFontAndSize(bf, _fSize);

            Single anchoDiag = (Single)Math.Sqrt(Math.Pow((tamPagina.Height - 120), 2) + Math.Pow((tamPagina.Width - 60), 2));
            Single porc = (Single)_procValue * (anchoDiag / bf.GetWidthPoint(texto, _fSize));
            over.SetHorizontalScaling(porc);

            double angPage = 0;

            over.SetTextMatrix((float)Math.Cos(angPage), (float)Math.Sin(angPage), (float)((-1F) * Math.Sin(angPage)), (float)Math.Cos(angPage), 28F, (float)tamPagina.Height - _topDistant);
            over.ShowText(texto);
        }


        private void WriteTextToDocumentLeft(BaseFont bf, Rectangle tamPagina, PdfContentByte over, PdfGState gs, string texto)
        {
            float _fSize = 10;
            int _procValue = 58;

            int _topDistant = 15;
            over.SetGState(gs);
            over.SetRGBColorFill(0, 0, 0);
            over.SetTextRenderingMode(PdfContentByte.TEXT_RENDER_MODE_FILL);
            over.SetFontAndSize(bf, _fSize);

            Single anchoDiag = (Single)Math.Sqrt(Math.Pow((tamPagina.Height - 120), 2) + Math.Pow((tamPagina.Width - 60), 2));
            Single porc = (Single)_procValue * (anchoDiag / bf.GetWidthPoint(texto, _fSize));
            over.SetHorizontalScaling(porc);

            double angPage = (-1) * Math.Atan((tamPagina.Height - 60) / (tamPagina.Width - 60));


            over.SetTextMatrix(0, 1, -1, 0, _topDistant, 100F);
            over.ShowText(texto);
        }


    }
}
