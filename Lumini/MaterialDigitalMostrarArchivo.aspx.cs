using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
namespace Lumini
{
    public partial class MaterialDigitalMostrarArchivo : System.Web.UI.Page
    {
        private MaterialManager _materialManager    = new MaterialManager();
        private MaterialExtracurricularManager _materialextraManager = new MaterialExtracurricularManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            var option=Request.Params["op"];
            if (option != string.Empty)
            {
                byte[] file = null;
                switch (option) { 
                    case "original":
                        var materialID = Convert.ToInt32(Request.Params["id"]);
                        file = _materialManager.GetAttachment(materialID);
                        Response.ContentType = "application/pdf";

                            Response.AddHeader("Content-Disposition", "inline;filename=" + materialID +".pdf");
                            Response.OutputStream.Write(file, 0, file.Length);
                            Response.Flush();
                            Response.End();
                        break;

                    case "extracurricular":
                        var envioID                             = Convert.ToInt32(Request.Params["id"]);
                        MaterialExtracurricular materialextra   = _materialextraManager.Get(envioID);

                        file = File.ReadAllBytes(materialextra.ReferenciaAlDocumento);
                        Response.ContentType = "application/pdf";

                        Response.AddHeader("Content-Disposition", "inline;filename=" + materialextra.Nombre + ".pdf");
                        Response.OutputStream.Write(file, 0, file.Length);
                        Response.Flush();
                        Response.End();
                        break;

                    case "nuevo":
                        var path = Request.Params["path"];
                        if (File.Exists(path))
                        {
                            file = File.ReadAllBytes(path);

                            switch (Path.GetExtension(Path.GetFileName(path)))
                            {
                                case ".pdf":
                                    Response.ContentType= "application/pdf";
                                    break;
                                case ".xls":
                                    Response.ContentType="application/vnd.ms-excel";
                                    break;
                                case ".xlsx":
                                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                    break;
                                case ".ppt":
                                    Response.ContentType = "application/vnd.ms-powerpoint";
                                    break;
                                case ".pptx":
                                    Response.ContentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                                    break;
                                case ".doc":
                                    Response.ContentType = "application/msword";
                                    break;
                                case ".docx":
                                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                                    break;


                            }
                            

                            Response.AddHeader("Content-Disposition", "inline;filename=" + Path.GetFileName(path));
                            Response.OutputStream.Write(file, 0, file.Length);
                            Response.Flush();
                            Response.End();
                        }
                        break;

                    case "iese":
                        var pathIESE = System.Configuration.ConfigurationManager.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE_APERTURA"] + Request.Params["id"].ToString() + ".pdf";
                        if (File.Exists(pathIESE))
                        {
                            file = File.ReadAllBytes(pathIESE);
                            Response.ContentType = "application/pdf";
                            Response.AddHeader("Content-Disposition", "inline;filename=" + Path.GetFileName(pathIESE));
                            Response.OutputStream.Write(file, 0, file.Length);
                            Response.Flush();
                            Response.End();
                        }
                        break;
                
                }
                
                
            }
            
        }
    }
}