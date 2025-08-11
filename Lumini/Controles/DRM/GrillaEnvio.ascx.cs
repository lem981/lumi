using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using Telerik.Web.UI;
using AjaxControlToolkit;
using System.IO;
using System.Net;
using System.Configuration;
using Lumini.BusinessEntities;
using System.Web.Services;
using Lumini.BusinessLogic;
using System.Web.Script.Services;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.EnviosDRM;
using iTextSharp.text.pdf;


namespace Lumini.Controles.DRM
{
    public partial class GrillaEnvio: System.Web.UI.UserControl, INamingContainer
    {

        public static List<MaterialDRM> MaterialesSeleccionados
        {
            get { return (HttpContext.Current.Session["materialesDRMSeleccionados"] != null) ? ((List<MaterialDRM>)HttpContext.Current.Session["materialesDRMSeleccionados"]) : (new List<MaterialDRM>()); }
            set { HttpContext.Current.Session.Add("materialesDRMSeleccionados", value); }
        }

        public List<MaterialDRM> MaterialesAdjuntos
        {
            get { return (Session["materialesAdjuntosDRMSeleccionados"] != null) ? ((List<MaterialDRM>)Session["materialesAdjuntosDRMSeleccionados"]) : (new List<MaterialDRM>()); }
            set { Session.Add("materialesAdjuntosDRMSeleccionados", value); }
        }

        private ZipDRMManager _zipManager = new ZipDRMManager();

        public void RefreshData() 
        {
            grid.DataSource = MaterialesSeleccionados;           
            grid.DataBind();
        }

        public void FillData()
        {
            MaterialesSeleccionados = this.MainDataSource.Materiales;
            grid.DataSource         = MaterialesSeleccionados;
            grid.DataBind();
        }

        public void FillDataAdjuntos()
        {
            MaterialesAdjuntos      = this.MainDataSource.MaterialAdjuntos;
            grdAdjuntos.DataSource  = MaterialesAdjuntos;
            grdAdjuntos.DataBind();
        }

        public MaterialDRM AttachMaterialAdjunto
        {
            get
            {
                return (MaterialDRM)Session["AttachMaterialAdjunto"];
            }
            set
            {
                Session["AttachMaterialAdjunto"] = value;
            }
        }
       
        public bool HabilitarMateriales
        {
            get
            {
                if (Session["HabilitarMateriales"] == null)
                {
                    Session["HabilitarMateriales"] = false;
                }
                return Convert.ToBoolean(Session["HabilitarMateriales"]);
            }
            set
            {
                Session["HabilitarMateriales"] = value;
            }
        }

        protected bool EdicionHabilitada()
        {
            return HabilitarMateriales;
        }
       

        public EnvioDRM MainDataSource
        {
            get
            {
                if (Session["mainDataSource"] == null)
                {
                    Session["mainDataSource"] = new EnvioDRM();
                }
                return Session["mainDataSource"] as EnvioDRM;
            }
            set
            {
                Session["mainDataSource"] = value;
            }
        }
        public bool MaterialAdjuntoCargado {
            get
            {
                if (Session["materialAdjuntoCargado"] == null)
                {
                    Session["materialAdjuntoCargado"] = false;
                }
                return Convert.ToBoolean(Session["materialAdjuntoCargado"]);
            }
            set
            {
                Session["materialAdjuntoCargado"] = value;
            }
        }
        public string MaterialAdjuntoName {
            get
            {
                if (Session["materialAdjuntoName"] == null)
                {
                    Session["materialAdjuntoName"] = String.Empty;
                }
                return Session["materialAdjuntoName"].ToString();
            }
            set
            {
                Session["materialAdjuntoName"] = value;
            }
        }
        public string MaterialAdjuntoPath {
            get
            {
                if (Session["materialAdjuntoPath"] == null)
                {
                    Session["materialAdjuntoPath"] = String.Empty;
                }
                return Session["materialAdjuntoPath"].ToString();
            }
            set
            {
                Session["materialAdjuntoPath"] = value;
            }
        }
        //Propiedades Edit
        public int NewEditIndex
        {
            get
            {
                if (Session["gridNewEditIndex"] == null)
                {
                    Session["gridNewEditIndex"] = -1;
                }
                return (int)Session["gridNewEditIndex"];
            }
            set
            {
                Session["gridNewEditIndex"] = value;
            }
        }

        public string NewEditGridId
        {
            get
            {
                if (Session["gridNewEditGridId"] == null)
                {
                    Session["gridNewEditGridId"] = String.Empty;
                }
                return Session["gridNewEditGridId"].ToString();
            }
            set
            {
                Session["gridNewEditGridId"] = value;
            }
        }

        //Propiedades Attachment 
        public string AttachmentRow {
            get 
            {
                if (Session["attachmentRowId"] == null)
                {
                    Session["attachmentRowId"] = String.Empty;
                }
                return Session["attachmentRowId"].ToString();
            }
            set 
            {
                Session["attachmentRowId"] = value;
            }
        }

        public string AttachmentGrid {
            get
            {
                if (Session["attachmentGrid"] == null)
                {
                    Session["attachmentGrid"] = String.Empty;
                }
                return Session["attachmentGrid"].ToString();
            }
            set
            {
                Session["attachmentGrid"] = value;
            }
        }

       
       
      
        
        protected void Page_Load(object sender, EventArgs e)
        {

            //btnAddMaterialAcademico.Attributes.Add("OnClick", string.Format("btnAddMaterialAcademico_click('{0}')", IframeSerchMaterial.ClientID));
            grdAdjuntos.PageIndexChanging   += new GridViewPageEventHandler(grdAdjuntos_PageIndexChanging);
            grdAdjuntos.RowEditing          += new GridViewEditEventHandler(grdAdjuntos_RowEditing);

            btnAddMaterialAcademico.Enabled = HabilitarMateriales;
            fileUploadMaterial.Enabled      = HabilitarMateriales;
            btnUpload.Enabled               = HabilitarMateriales;

            if (!IsPostBack) {

                this.AttachmentGrid         = null;
                this.AttachmentRow          = null;
                this.AttachMaterialAdjunto  = null;

                NewEditGridId = null;
                NewEditIndex = -1;

            }
        }

        public void btnCerrarSerachMaterial_Click(object sender, EventArgs e)
        {
            ImportarMA();
            ModalPopupExtender1.Hide();
            RefreshData();
        }


        protected void fileUpload_Complete(object sender, AsyncFileUploadEventArgs e)
        {
             AsyncFileUpload asyn = (AsyncFileUpload)sender;
             try
             {
                

                if (MaterialesAdjuntos.Count == 0)
                    MaterialesAdjuntos = new List<MaterialDRM>();

                Stream s = asyn.FileContent;
                
                PdfReader reader = new PdfReader(s);

                if (reader.IsEncrypted())
                {
                    throw new Exception("No se puede adjuntar el archivo porque el mismo se encuentra protegido.");
                }

                MaterialDRM _newObj = new MaterialDRM();
                _newObj.Documento = asyn.FileBytes;
                _newObj.NombreAdjunto = asyn.FileName;
                _newObj.Titulo = asyn.FileName;

                var _r1 = from _d in MaterialesAdjuntos
                          where _d.NombreAdjunto == _newObj.NombreAdjunto
                          select _d;

                this.AttachMaterialAdjunto = _newObj;
                
                 if (_r1.Count() > 0)
                    throw new Exception("El material adjunto [" + this.AttachMaterialAdjunto.NombreAdjunto + "] ya se encuentra agregado.");

             }
             catch (Exception ex)
             {

                  string script = "alert('" + ex.Message + "');";
                  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "size", script, true);
             }
           
        }


        protected void btnUpload_Click(object sender, EventArgs e)
        {
             try
             {
                    if (this.AttachMaterialAdjunto == null)
                        return;

                    var _r1 = from _d in MaterialesAdjuntos
                              where _d.NombreAdjunto == this.AttachMaterialAdjunto.NombreAdjunto
                              select _d;

                    if (_r1.Count() > 0)
                    {
                        this.AttachMaterialAdjunto = null;
                        return;
                    }

                    MaterialesAdjuntos.Add(this.AttachMaterialAdjunto);
            
                    CargarGrillaAdjuntos(grdAdjuntos);

             }
             catch (Exception ex)
             {

                  string script = "alert('" + ex.Message + "');";
                  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "size", script, true);
             }
            
            this.AttachMaterialAdjunto = null;

        }

        protected void btnfuCancel_Click(object sender, EventArgs e)
        {
            this.AttachMaterialAdjunto = null;
        }

        void grdAdjuntos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int indice = grdAdjuntos.PageSize * grdAdjuntos.PageIndex + e.NewEditIndex;
            eliminarAdjunto(grdAdjuntos, indice);
        }

        protected void AsyncUpload1_FileUploaded(object sender, FileUploadedEventArgs e)
        {
            try
            {
                _importarAdjunto(grdAdjuntos, e);
            }
            catch (Exception ex)
            {

                lblMessageError2.Text = ex.Message;

                upMensaje2.Update();

                ModalPopupMessageBox2.Show();

                return;
            }
        }


        /// <summary>
        /// Controla el evento PageIndexChanginig
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void grdAdjuntos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdAdjuntos.PageIndex = e.NewPageIndex;
            CargarGrillaAdjuntos(grdAdjuntos);
        }

        protected void grid_dataBound(object sender, EventArgs e)
        {
            var grid = sender as GridView;
            foreach (GridViewRow row in grid.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    var material = MaterialesSeleccionados.ElementAt(row.RowIndex);
                    if (material.EnEliminacion)
                    {
                        row.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        protected void grid_RowCreated(object sender, EventArgs e)
        {
            var grid = sender as GridView;

            if (!this.MainDataSource.isPublishing)
                grid.Columns[3].Visible = false;
        }


        protected void grid_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var grid = sender as GridView;
            this.NewEditIndex = e.NewEditIndex;
            this.NewEditGridId = grid.ClientID;

            grid.EditIndex = this.NewEditIndex;

            RefreshData();
        }


        protected void grid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid=null;
            switch (e.CommandName)
            {
                case "Adjuntar":
                   
                    this.AttachmentRow = e.CommandArgument.ToString();
                    grid = sender as GridView;

                    mdpextUpload.Show();
                   
                    break;
                
                case "EliminarAdjunto":
                    grid = sender as GridView;

                    var material = MaterialesSeleccionados[Convert.ToInt32(e.CommandArgument)];

                    material.ReferenciaAlDocumento  = null;
                    material.NombreAdjunto          = null;
                    material.AdjuntoOriginal        = null;
                    material.IsDeletingFile         = true;

                    this.RefreshData();
                    
                    break;
            
                case "Eliminar":

                    var materiales = MaterialesSeleccionados;
                    var m = materiales[Convert.ToInt32(e.CommandArgument)];
                    if (m.IdMaterial != 0)
                   {
                       m.EnEliminacion = true;
                   }
                   else
                   {
                       MaterialesSeleccionados.Remove(m);
                   }

                   this.RefreshData();

                 break;
            }
        }


        protected void grdMaterialesAdjuntos_dataBound(object sender, EventArgs e)
        {
            var grid = sender as GridView;
            foreach (GridViewRow row in grid.Rows)
            {
                
                var material = MaterialesAdjuntos.ElementAt(row.RowIndex);
                if (material.EnEliminacion)
                {
                    HyperLink hpl = (HyperLink)row.FindControl("btnAdjunto2");
                    hpl.ForeColor = System.Drawing.Color.Red;
                    hpl.CssClass = "";

                    Image img = (Image)row.FindControl("imgGC");
                    img.Visible = true;

                }
                
            }
        }


        protected void grdMaterialesAdjuntos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Eliminar")
            {
                var materiales = MaterialesAdjuntos;
                var material = materiales[Convert.ToInt32(e.CommandArgument)];
                if (material.IdMaterial != 0)
                {
                    material.EnEliminacion = true;
                }
                else
                {
                    MaterialesAdjuntos.Remove(material);
                }

                CargarGrillaAdjuntos(grdAdjuntos);
            }
        }



      
      

        protected void SaveButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
            var grid = imageButton.Parent.Parent.Parent.Parent as GridView;

            var materiales = MaterialesSeleccionados;
            var material = materiales[Convert.ToInt32(this.NewEditIndex)];
                
            TextBox tb2 = (TextBox)grid.Rows[grid.EditIndex].FindControl("txtLink");

            if (!String.IsNullOrEmpty(tb2.Text))
            {
                if (!tb2.Text.ToLower().Contains("http"))
                    material.LinkSingleClick = "http:\\\\" + tb2.Text;
                else
                    material.LinkSingleClick = tb2.Text;
            }

            this.NewEditGridId = String.Empty;
            this.NewEditIndex = -1;

            grid.EditIndex = -1;

            this.RefreshData();

          
        }

        protected void CancelButton_Click(object sender, ImageClickEventArgs e)
        {
            this.NewEditGridId = String.Empty;
            this.NewEditIndex = -1;
            grid.EditIndex = -1;

            this.RefreshData();
        }
      
        protected string CheckGestionDeCambio(object enAgregacion,object enEliminacion){
            if (Convert.ToBoolean(enAgregacion))
            {
                return "~/Imagenes/EnvioDigital/anadir-mas-verde-icono-5682-96.png";
            }
            if (Convert.ToBoolean(enEliminacion)) {
                return "~/Imagenes/EnvioDigital/falta-icono-6797-64.png";
            }
            return string.Empty;
        }

        protected string CheckGestionDeCambioTooltip(object enAgregacion, object enEliminacion)
        {
            if (Convert.ToBoolean(enAgregacion))
            {
                return "Material Agregado";
            }
            if (Convert.ToBoolean(enEliminacion)) {
                return "Material Eliminado";
            }
            return string.Empty;
        }



        private void ImportarMA()
        {
            try
            {
                _ImportarMaterialAcademicoSeleccionados();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        
        protected bool CheckGCImageVisible(object enAgregacion, object enEliminacion) {
            return Convert.ToBoolean(enEliminacion) || Convert.ToBoolean(enAgregacion);
        }


        public bool AdjuntosReady
        {
            get { return Convert.ToBoolean(hdnAdjuntosReady.Value); }
            set { hdnAdjuntosReady.Value = value.ToString(); }
        }


        #region Materiales Academicos

        /// <summary>
        /// Agrega los materiales academicos seleccionados
        /// </summary>
        public static void _ImportarMaterialAcademicoSeleccionados()
        {
            if (HttpContext.Current.Session["drmmanual"] != null)
            {
                if (MaterialesSeleccionados.Count == 0)
                    MaterialesSeleccionados = new List<MaterialDRM>();

                foreach (int _i in ((List<int>)HttpContext.Current.Session["drmmanual"]))
                {
                    var _add = from ma in MaterialesSeleccionados
                               where ma.IdSiplac == _i
                               select ma;
                    if (_add.Count() == 0)
                        MaterialesSeleccionados.Add((new MaterialDRMManager()).MapperMaterialAcademico((new MaterialAcademicoManager()).Get(_i)));
                }

            }
        }

        /// <summary>
        /// Carga la grilla materiales academicos
        /// </summary>
        /// <param name="grdMaterialesAcademicos"></param>
        internal void CargarListaMaterialesAcademicos(object grdMaterialesAcademicos)
        {
            GridView _oGrid = ((GridView)grdMaterialesAcademicos);
            _oGrid.DataSource = MaterialesSeleccionados;
            _oGrid.DataBind();
        }

        #endregion


        #region Adjuntar Archivos

        /// <summary>
        /// Agrega el archivo adjunto a la lista
        /// </summary>
        /// <param name="grdAdjunto"></param>
        /// <param name="upFile"></param>
        internal void _importarAdjunto(object grdAdjunto, Telerik.Web.UI.FileUploadedEventArgs e)
        {
            if (MaterialesAdjuntos.Count == 0)
                MaterialesAdjuntos = new List<MaterialDRM>();

            Stream s = e.File.InputStream;

            PdfReader reader = new PdfReader(s);

            if (reader.IsEncrypted())
                throw new Exception("No se puede adjuntar el archivo porque el mismo se encuentra protegido.");

            byte[] FileBytes = new byte[e.File.InputStream.Length];
            e.File.InputStream.Read(FileBytes, 0, FileBytes.Length);

            MaterialDRM _newObj     = new MaterialDRM();
            _newObj.Documento       = FileBytes;
            _newObj.NombreAdjunto   = e.File.FileName;
            _newObj.Titulo          = e.File.FileName;
           

            var _r1 = from _d in MaterialesAdjuntos
                      where _d.NombreAdjunto == _newObj.NombreAdjunto
                      select _d;

            if (_r1.Count() > 0)
                MaterialesAdjuntos.Remove(_r1.ElementAt(0));

            MaterialesAdjuntos.Add(_newObj);
            CargarGrillaAdjuntos(grdAdjunto);
          
        }

        internal void eliminarAdjunto(object grdAdjunto, int indice)
        {
            MaterialesAdjuntos.RemoveAt(indice);
            CargarGrillaAdjuntos(grdAdjunto);
        }

        /// <summary>
        /// Carga la grilla con los archivos adjuntos
        /// </summary>
        /// <param name="grdAdjunto"></param>
        internal void CargarGrillaAdjuntos(object grdAdjunto)
        {
            GridView _oGrid = ((GridView)grdAdjunto);
            _oGrid.DataSource = MaterialesAdjuntos;
            _oGrid.DataBind();
        }

        

        #endregion



        protected string GetAttachName(object newAttach, object originalAttach, object origen, object codigo)
        {
            if (origen != null)
            {
                if (origen.ToString() == "IESE")
                {
                    if (newAttach != null)
                        return TruncarArchivo(newAttach.ToString());

                    if (originalAttach == null)
                        return String.Empty;
                   
                    if (codigo != null)
                    {
                        return TruncarArchivo(codigo.ToString());
                    }

                }
                else
                {
                    if (newAttach != null)
                    {
                        return TruncarArchivo(newAttach.ToString());
                    }
                    else
                    {
                        if (originalAttach != null)
                        {
                            return TruncarArchivo(originalAttach.ToString());
                        }
                    }
                }
            }
            return null;
        }

        protected string GetTooltip(object newAttach, object originalAttach, object origen, object codigo)
        {
            if (origen != null)
            {
                if (origen.ToString() == "IESE")
                {
                    if (codigo != null)
                    {
                        return codigo.ToString();
                    }
                }
                else
                {
                    if (newAttach != null)
                    {
                        return newAttach.ToString();
                    }
                    else
                    {
                        if (originalAttach != null)
                        {
                            return originalAttach.ToString();
                        }
                    }
                }
            }

            return null;

        }


        protected string BuildUrl(object IdMaterial, object Index, object IdSiplac, object origen, object tipo)
        {
            string url = null;

            if (IdMaterial.ToString() == String.Empty || IdMaterial.ToString() == "-1")
            {
                url = ConfigurationManager.AppSettings["URL_DESCARGA_PDF"] + "op=materialacademiconosave&Index=" + Index.ToString();
                return url;
            }

            if (!this.MainDataSource.isPublishing)
                url = ConfigurationManager.AppSettings["URL_DESCARGA_PDF"] + "op=materialacademico&IdEnvioDRM=" + this.MainDataSource.IdEnvio.ToString() + "&IdMaterial=" + IdMaterial.ToString();
            else
                url = ConfigurationManager.AppSettings["URL_DESCARGA_PDF"] + "op=materialacademicoPublishing&IdEnvioDRM=" + this.MainDataSource.IdEnvio.ToString() + "&IdMaterial=" + IdMaterial.ToString();
           
            return url;
        }

        protected string BuildUrlAdjunto(object IdMaterial, object Index)
        {
            string url              = null;
        

            if (IdMaterial.ToString() == String.Empty || IdMaterial.ToString() == "-1")
            {
                url = ConfigurationManager.AppSettings["URL_DESCARGA_PDF"] + "op=materialadjuntonosave&Index=" + Index.ToString();              
                return url;
            }

            url = ConfigurationManager.AppSettings["URL_DESCARGA_PDF"] + "op=materialadjunto&IdEnvioDRM=" + this.MainDataSource.IdEnvio.ToString() + "&IdMaterial=" + IdMaterial.ToString();

            return url;
        }


        protected string TruncarLabel(object text, int c)
        {
            if (text != null)
            {

                if (text.ToString().Length > c)
                {
                    return text.ToString().Remove(c) + "...";
                }
                else
                {
                    return text.ToString();
                }
            }
            return string.Empty;
        }

        protected string TruncarArchivo(string archivo, int lenght = 20)
        {
            if (archivo.Length > lenght)
            {
                return archivo.Remove(lenght) + "...";
            }
            else
            {
                return archivo;
            }
        }

        protected string FormatBloqueFecha(DateTime value)
        {
            return string.Format("{0:dddd, dd \\de MMMM \\de yyyy}", value);
        }

        //METODOS DE CONTROLES DE VISIBILIDAD GRILLA
        protected bool CheckAdjuntoActivo(string origen, string tipo)
        {

            if ((origen == "IAE") || (origen == "IESE"))
            {

                return !(tipo == "Nota Técnica" || tipo == "Caso");

            }
            else
            {
                return true;
            }
        }

      
        protected bool CheckCopias(object copias)
        {

            if (copias != null && (int)copias > 0)
                return true;
           
            return false;
        }

        protected bool CheckLinkNull(object link)
        {
            if (link != null)
            {
                return String.IsNullOrEmpty(link.ToString());
            }
            return true;
        }
        protected bool CheckAdjuntoReady(object nombreArchivo, object archivoOriginal)
        {

            return nombreArchivo != null || archivoOriginal != null;

        }

        protected bool CheckArchivoIESE(object origen, object idSiplac, object tipo)
        {
            if (origen != null)
            {
                if (origen.ToString() == "IESE" && (tipo.ToString() == "Nota Técnica" || tipo.ToString() == "Caso"))
                {
                    var pathIESE = System.Configuration.ConfigurationManager.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE_APERTURA"] + idSiplac.ToString() + ".pdf";
                    if (File.Exists(pathIESE))
                    {
                        return true;
                    }
                    else
                    {
                        AdjuntosReady = false;
                        return false;
                    }
                }
            }

            return true;
        }




      

    }
}
