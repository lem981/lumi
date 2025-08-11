using System;
using System.Web;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Log;
using Lumini.BusinessLogic.Enumeraciones;

namespace Lumini_Test_DRM                                                           
{
    public partial class _Default : System.Web.UI.Page
    {
        //REQUERIR PARAMETRO ID DRM
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Request.Params["drmid"] != null)
            {
                try
                {
                    string drmId = Request.Params["drmid"];
                    if (drmId == null)
                    {
                        Exception ex = new Exception("El parámetro drmid es nulo");
                        throw ex;
                    }

                    if (drmId.Equals(string.Empty))
                    {
                        Exception ex = new Exception("El parámetro drmid está vacío");
                        throw ex;
                    }

                    bool _isManual = false;
                    if ((new DrmManager()).Get(new Guid(drmId)).idMaterialAcademico == 0)
                        _isManual = true;

                    MaterialAcademico ma = new MaterialAcademico();
                    if (!_isManual)
                        ma = (new MaterialAcademicoManager()).Get((new DrmManager()).Get((new Guid(drmId))).idMaterialAcademico);

                    bool _generarWater = !(new UsuarioIAEPublishingManager()).isUsuarioExcentoDoNotCopyByDRM(new Guid(drmId));
                    byte[] _buffer;
                    if (!_isManual)
                    {
                        _buffer = ((new Lumini_PDF_Encryptation.Encrypted()).EncryptationPDF(ma.DocumentoPDF, Request.ServerVariables["REMOTE_ADDR"].ToString(), drmId, _generarWater));
                    }
                    else
                    {
                        object _documentoManual = (new DrmManualManager()).Get((new DrmManager()).Get(drmId).IdDrmManual.Value).Documento;
                        _buffer = ((new Lumini_PDF_Encryptation.Encrypted()).EncryptationPDF(_documentoManual, Request.ServerVariables["REMOTE_ADDR"].ToString(), drmId, _generarWater));
                    }


                    viewPDF(_buffer);
                }
                catch(Exception ex)
                {
                    logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.GrpConsulta_PDF, Modulos.GrpConsulta_PDF);
                    return;
                }
            }
            else
            {
                if (Request.Params["IdMaterial"] != null && Request.Params["IdMaterial"].ToString().Trim() != string.Empty)
                {
                    try
                    {
                        string idMaterial = Request.Params["IdMaterial"];

                        MaterialAcademico ma = new MaterialAcademico();
                        ma = (new MaterialAcademicoManager()).Get(System.Convert.ToInt32(idMaterial));

                        byte[] _buffer;
                        _buffer = ((new Lumini_PDF_Encryptation.Encrypted()).EncryptationPDF(ma.DocumentoPDF, System.Convert.ToInt32(idMaterial)));

                        viewPDF(_buffer);
                    }
                    catch (Exception ex)
                    {
                        logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.GrpConsulta_PDF, Modulos.GrpConsulta_PDF);
                        return;
                    }
                }
                else
                {
                    Response.Write("El parámetro IdMaterial es nulo o vacío");
                }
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
