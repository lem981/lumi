using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using System.IO;
using Lumini.BusinessLogic.Security;
//using FileOpen.WebPublisher3.Encryptor;

namespace Lumini_Test_DRM                                                           
{
    public partial class _Descargar : System.Web.UI.Page
    {
        //REQUERIR PARAMETRO ID DRM
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Request.Params["drmid"] != null)
            {

                string drmId = Request.Params["drmid"];
                if (drmId == null)
                    Response.Write("Debe ingresar el DRMId en el parámetro [drmid] en la url");

                if (drmId.Equals(string.Empty))
                    Response.Write("Debe ingresar el DRMId en el parámetro [drmid] en la url");

                bool _isManual = false;
                if ((new DrmManager()).Get(new Guid(drmId)).idMaterialAcademico == 0)
                    _isManual = true;

                MaterialAcademico ma = new MaterialAcademico();
                if(!_isManual)
                     ma = (new MaterialAcademicoManager()).Get((new DrmManager()).Get((new Guid(drmId))).idMaterialAcademico);

                bool _generarWater = !(new UsuarioIAEPublishingManager()).isUsuarioExcentoDoNotCopyByDRM(new Guid(drmId));
                byte[] _buffer;
                if (!_isManual)
                {
                    //_buffer = ((new Lumini_PDF_Encryptation.Encrypted()).EncryptationPDF(ma.DocumentoPDF, Request.ServerVariables["REMOTE_ADDR"].ToString(), drmId, _generarWater));

                }
                else
                {
                    object _documentoManual = (new DrmManualManager()).Get((new DrmManager()).Get(drmId).IdDrmManual.Value).Documento;
                    string docName = (new DrmManualManager()).Get((new DrmManager()).Get(drmId).IdDrmManual.Value).Descripcion;
                    //_buffer = ((new Lumini_PDF_Encryptation.Encrypted()).EncryptationPDF(_documentoManual, Request.ServerVariables["REMOTE_ADDR"].ToString(), drmId, _generarWater));
                    Response.Clear();
                    Response.Charset = string.Empty;
                    
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + docName);

                    Response.Charset = "ISO-8859-1";
                    Response.BinaryWrite((byte[])_documentoManual);
                    Response.End();
                }
            }
            else
            {
                Response.Write("Debe ingresar el DRMId en el parámetro [drmid] en la url");
            }
        }        

      
                           
        void viewPDF(byte[] pdf)
        {         
            Response.ContentType = "application/pdf";
            
            HttpContext.Current.Response.ClearContent();

            HttpContext.Current.Response.ClearHeaders();

            HttpContext.Current.Response.ContentType = "application/pdf";

            HttpContext.Current.Response.AddHeader("Content-Disposition", "inline;filename=temp.pdf");

            HttpContext.Current.Response.BinaryWrite(pdf);

            HttpContext.Current.Response.End();            
        }
    }
}
