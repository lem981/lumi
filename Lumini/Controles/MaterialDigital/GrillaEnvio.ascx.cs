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
namespace Lumini.Controles.MaterialDigital
{
    public enum TipoSolapa {
        MaterialAEnviar = 0,
        MaterialEnClase = 1
    }
    public partial class GrillaEnvio : System.Web.UI.UserControl,INamingContainer
    {
        private TipoSolapa _tiposolapa;

        private ZipManager _zipManager = new ZipManager();

        public void RefreshData() 
        {
            mainRepeater.DataSource = this.MainDataSource.GetBloquesPorFecha();
            mainRepeater.DataBind();
            if (this.Solapa == TipoSolapa.MaterialAEnviar)
            {
                this.txtLinkOneDrive.Text = this.MainDataSource.LinkOneDrive;
                this.txtUrlAulaVirtual.Text = this.MainDataSource.UrlAulaVirtual;
                this.txtPasswordAulaVirtual.Text = this.MainDataSource.PasswordAulaVirtual;
            }
        }

        private string getSessionVariable(string variable) {
            return variable + "_" + this.Solapa.ToString();
        }

        public bool HabilitarMateriales
        {
            get
            {
                if (Session[getSessionVariable("HabilitarMateriales")] == null)
                {
                    Session[getSessionVariable("HabilitarMateriales")] = false;
                }
                return Convert.ToBoolean(Session[getSessionVariable("HabilitarMateriales")]);
            }
            set
            {
                Session[getSessionVariable("HabilitarMateriales")] = value;
            }
        }

        protected bool EdicionHabilitada()
        {
            return HabilitarMateriales;
        }

        public Envio MainDataSource
        {
            get
            {
                if (Session["mainDataSource"] == null)
                {
                    Session["mainDataSource"] = new Envio();
                }
                return Session["mainDataSource"] as Envio;
            }
            set
            {
                Session["mainDataSource"] = value;
            }
        }
        public bool MaterialAdjuntoCargado {
            get
            {
                if (Session[getSessionVariable("materialAdjuntoCargado")] == null)
                {
                    Session[getSessionVariable("materialAdjuntoCargado")] = false;
                }
                return Convert.ToBoolean(Session[getSessionVariable("materialAdjuntoCargado")]);
            }
            set
            {
                Session[getSessionVariable("materialAdjuntoCargado")] = value;
            }
        }
        public string MaterialAdjuntoName {
            get
            {
                if (Session[getSessionVariable("materialAdjuntoName")] == null)
                {
                    Session[getSessionVariable("materialAdjuntoName")] = String.Empty;
                }
                return Session[getSessionVariable("materialAdjuntoName")].ToString();
            }
            set
            {
                Session[getSessionVariable("materialAdjuntoName")] = value;
            }
        }
        public string LinkOneDrive
        {
            get
            {
                return this.txtLinkOneDrive.Text;
            }
            set
            {
                this.txtLinkOneDrive.Text = value;
            }
        }

        public string UrlAulaVirtual
        {
            get
            {
                return this.txtUrlAulaVirtual.Text;
            }
            set
            {
                this.txtUrlAulaVirtual.Text = value;
            }
        }

        public string PasswordAulaVirtual
        {
            get
            {
                return this.txtPasswordAulaVirtual.Text;
            }
            set
            {
                this.txtPasswordAulaVirtual.Text = value;
            }
        }

        public string MaterialAdjuntoPath {
            get
            {
                if (Session[getSessionVariable("materialAdjuntoPath")] == null)
                {
                    Session[getSessionVariable("materialAdjuntoPath")] = String.Empty;
                }
                return Session[getSessionVariable("materialAdjuntoPath")].ToString();
            }
            set
            {
                Session[getSessionVariable("materialAdjuntoPath")] = value;
            }
        }
        //Propiedades Edit
        public int NewEditIndex
        {
            get
            {
                if (Session[getSessionVariable("gridNewEditIndex")] == null)
                {
                    Session[getSessionVariable("gridNewEditIndex")] = -1;
                }
                return (int)Session[getSessionVariable("gridNewEditIndex")];
            }
            set
            {
                Session[getSessionVariable("gridNewEditIndex")] = value;
            }
        }

        public string NewEditGridId
        {
            get
            {
                if (Session[getSessionVariable("gridNewEditGridId")] == null)
                {
                    Session[getSessionVariable("gridNewEditGridId")] = String.Empty;
                }
                return Session[getSessionVariable("gridNewEditGridId")].ToString();
            }
            set
            {
                Session[getSessionVariable("gridNewEditGridId")] = value;
            }
        }

        //Propiedades Attachment 
        public string AttachmentRow {
            get 
            {
                if (Session[getSessionVariable("attachmentRowId")] == null)
                {
                    Session[getSessionVariable("attachmentRowId")] = String.Empty;
                }
                return Session[getSessionVariable("attachmentRowId")].ToString();
            }
            set 
            {
                Session[getSessionVariable("attachmentRowId")] = value;
            }
        }

        public string AttachmentGrid {
            get
            {
                if (Session[getSessionVariable("attachmentGrid")] == null)
                {
                    Session[getSessionVariable("attachmentGrid")] = String.Empty;
                }
                return Session[getSessionVariable("attachmentGrid")].ToString();
            }
            set
            {
                Session[getSessionVariable("attachmentGrid")] = value;
            }
        }

        public string AttachmentActive
        {
            get
            {
                if (Session["attachmentActive"] == null)
                {
                    Session["attachmentActive"] = String.Empty;
                }
                return Session["attachmentActive"].ToString();
            }
            set
            {
                Session["attachmentActive"] = value;
            }
        }

        public bool AdjuntosReady 
        {
            get { return Convert.ToBoolean(hdnAdjuntosReady.Value); }
            set { hdnAdjuntosReady.Value = value.ToString(); }
        }
       
        public bool AlertMaterialAdjuntoVisible {
            get { return lblMesajeCargarArchivo.Visible; }
            set { lblMesajeCargarArchivo.Visible=value;  }
        }

        public TipoSolapa Solapa
        {
            get
            {
                return this._tiposolapa;
            }
            set
            {
                this._tiposolapa = value;
            }
        }


        protected void Page_PreRender(object sender, EventArgs e) {
            if (!this.MaterialAdjuntoCargado)
            {
                if (System.IO.File.Exists(this.MaterialAdjuntoPath))
                {
                    System.IO.File.Delete(this.MaterialAdjuntoPath);
                }
            }
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack) { 
                this.AttachmentGrid = null;
                this.AttachmentRow = null;


                NewEditGridId = null;
                NewEditIndex = -1;

                this.tableZoom.Visible = this.Solapa == TipoSolapa.MaterialAEnviar;
                this.tableAdjunto.Visible = this.Solapa == TipoSolapa.MaterialAEnviar;

            }
            
        }

        protected void GridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var grid = sender as GridView;
            this.NewEditIndex = e.NewEditIndex;
            this.NewEditGridId = grid.ClientID;

            RefreshData();
           
            
        }

        
        protected void actividadesRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var actividad = e.Item.DataItem as Actividad;
            var grid = e.Item.FindControl("grid") as GridView;
            
            string key = String.Empty;
            var bloquesForFecha = this.MainDataSource.GetBloquesPorFecha().ToList();
            foreach (var bloquePorFecha in bloquesForFecha)
            {
                foreach (var bloque in bloquePorFecha.Bloques)
                {
                    foreach (var act in bloque.Actividades)
                    {
                        if (act == actividad)
                        {
                            key = bloquesForFecha.IndexOf(bloquePorFecha).ToString();
                            key += "|" + bloquePorFecha.Bloques.IndexOf(bloque);
                            key += "|" + bloque.Actividades.IndexOf(act);
                            break;
                        }
                    }
                    if (key != string.Empty)
                        break;
                }
                if (key != string.Empty)
                    break;
            }

            grid.Attributes.Add("dataKey", key);
            
            if (actividad != null && grid != null)
            {
                if (grid.ClientID == this.NewEditGridId)
                    grid.EditIndex = this.NewEditIndex;

                if (this.Solapa == TipoSolapa.MaterialAEnviar)
                    grid.DataSource = actividad.MaterialesEnCarpeta;
                else
                    grid.DataSource = actividad.MaterialesEnClase;

                grid.DataBind();
            }
        }

        protected void gridMateriales_dataBound(object sender, EventArgs e) {
            var grid = sender as GridView;
            if (this.MainDataSource.IdEnvio != -1)
            {
                if (!String.IsNullOrEmpty(grid.Attributes["dataKey"]))
                {
                    var keyParts = grid.Attributes["dataKey"].Split("|".ToCharArray());
                    int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
                    int bloqueIndex = Convert.ToInt32(keyParts[1]);
                    int actividadIndex = Convert.ToInt32(keyParts[2]);

                    var bloquesPorFecha = this.MainDataSource.GetBloquesPorFecha();

                    foreach (GridViewRow row in grid.Rows)
                    {
                        IEnumerable<Material> listaMateriales;
                        if (this.Solapa == TipoSolapa.MaterialAEnviar)
                            listaMateriales = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnCarpeta;
                        else
                            listaMateriales = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnClase;

                        if (listaMateriales.Count() > 0)
                        {
                            var material = listaMateriales.ElementAt(row.RowIndex);
                            if (material.EnEliminacion)
                            {
                                row.ForeColor = System.Drawing.Color.Red;
                            }
                            if (material.EnAgregacion)
                            {
                                row.ForeColor = System.Drawing.Color.Green;
                            }
                        }
                    }
                }
                
            }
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
        
        protected bool CheckGCImageVisible(object enAgregacion, object enEliminacion) {
            return Convert.ToBoolean(enEliminacion) || Convert.ToBoolean(enAgregacion);
        }
        protected void SaveButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
            var grid = imageButton.Parent.Parent.Parent.Parent as GridView;

            if (!String.IsNullOrEmpty(grid.Attributes["dataKey"]))
            {
                var keyParts = grid.Attributes["dataKey"].Split("|".ToCharArray());
                int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
                int bloqueIndex = Convert.ToInt32(keyParts[1]);
                int actividadIndex = Convert.ToInt32(keyParts[2]);

                var bloquesPorFecha = this.MainDataSource.GetBloquesPorFecha();
                IEnumerable<Material> listaMateriales;
                if (this.Solapa == TipoSolapa.MaterialAEnviar)
                    listaMateriales = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnCarpeta;
                else
                    listaMateriales = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnClase;

                if (listaMateriales.Count() > 0)
                {
                    var material = listaMateriales.ElementAt(this.NewEditIndex);
                    TextBox tb2 = (TextBox)grid.Rows[grid.EditIndex].FindControl("txtLink");

                    material.LinkSingleClick = tb2.Text;

                    this.NewEditGridId = String.Empty;
                    this.NewEditIndex = -1;

                    this.RefreshData();
                }
            }
        }

        protected void CancelButton_Click(object sender, ImageClickEventArgs e)
        {
            this.NewEditGridId = String.Empty;
            this.NewEditIndex = -1;
            this.RefreshData();
        }


        //METODOS DE CONTROLES DE VISIBILIDAD GRILLA
        protected bool CheckAdjuntoActivo(string origen, string tipo) {

            if (origen == "IAE")
            {

                return !(tipo == "Nota Técnica" || tipo == "Caso");
                
            }
            else 
            {
                return true;
            }
        }
        
        protected bool CheckLinkNull(object link){
            if (link != null) {
                return String.IsNullOrEmpty(link.ToString());
            }
            return true;
        }
        protected bool CheckAdjuntoReady(object nombreArchivo,object archivoOriginal) {
            
                return nombreArchivo != null || archivoOriginal != null;
            
        }

        //MÉTODOS DE FORMATEO DE ITEMS DE GRILLA

        protected string TruncarArchivo(string archivo, int lenght = 20)
        {
            if (archivo.Length > lenght)
            {
                return archivo.Remove(lenght) + "...";
            }
            else {
                return archivo;
            }
        }

        protected string FormatBloqueFecha(DateTime value)
        {
            return string.Format("{0:dddd, dd \\de MMMM \\de yyyy}", value);
        }

        protected string GetTurno(int turno)
        {
            string t = string.Empty;
            switch (turno)
            {
                case 1:
                    t = "Mañana de Programa";
                    break;
                case 2:
                    t = "Mañana";
                    break;
                case 3:
                    t = "Mediodía";
                    break;
                case 4:
                    t = "Tarde";
                    break;
                case 5:
                    t = "Tarde de Programa";
                    break;
            }
            return t;
        }

        //FILE UPLOAD

        protected void gdvEnvio_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            GridView grid = null;
            switch (e.CommandName)
            {
                case "Adjuntar":
                    this.AttachmentRow = e.CommandArgument.ToString();
                    grid = sender as GridView;
                    this.AttachmentActive = this.Solapa.ToString();

                    if (!String.IsNullOrEmpty(grid.Attributes["dataKey"]))
                    {

                        this.AttachmentGrid = grid.Attributes["dataKey"];
                        mdpextUpload.Show();
                    }
                    break;
                case "EliminarAdjunto":
                    grid = sender as GridView;

                    if (!String.IsNullOrEmpty(grid.Attributes["dataKey"]))
                    {

                        var keyParts = grid.Attributes["dataKey"].Split("|".ToCharArray());
                        int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
                        int bloqueIndex = Convert.ToInt32(keyParts[1]);
                        int actividadIndex = Convert.ToInt32(keyParts[2]);

                        var bloquesPorFecha = this.MainDataSource.GetBloquesPorFecha();

                        IEnumerable<Material> listaMateriales;
                        if (this.Solapa == TipoSolapa.MaterialAEnviar)
                            listaMateriales = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnCarpeta;
                        else
                            listaMateriales = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnClase;

                        if (listaMateriales.Count() > 0)
                        {
                            var material = listaMateriales.ElementAt(Convert.ToInt32(e.CommandArgument));
                            //if(File.Exists(material.ReferenciaAlDocumento)){
                            //    File.Delete(material.ReferenciaAlDocumento);
                            //}
                            material.ReferenciaAlDocumento = null;
                            material.NombreAdjunto = null;
                            material.AdjuntoOriginal = null;
                            //material.IsDeletingFile = true;
                            this.RefreshData();
                        }
                    }
                    break;

            }
        }
           
        protected void fileUpload_Complete(object sender, EventArgs e)
        {       
            this.MaterialAdjuntoName    = fileUploadMaterialAdjunto.FileName;
            var ext                     = System.IO.Path.GetExtension(fileUploadMaterialAdjunto.FileName);
            var fname                   = System.IO.Path.GetFileNameWithoutExtension(fileUploadMaterialAdjunto.FileName);
            fname                       = _zipManager.ConvertirCaracteresInvalidos(fname);
            var fileToSave              = fname + "_" + Guid.NewGuid() + ext;
            this.MaterialAdjuntoPath    = System.Web.Configuration.WebConfigurationManager.AppSettings["TEMP_PATH"].ToString() + fileToSave;
            fileUploadMaterialAdjunto.PostedFile.SaveAs(this.MaterialAdjuntoPath);


        }

        
        protected void btnEliminarMaterialAdjunto_Click(object sender, ImageClickEventArgs e)
        {
            lblMesajeCargarArchivo.Visible      = true;
            this.AlertMaterialAdjuntoVisible    = true;
            Throbber.Visible                    = true;
            fileUploadMaterialAdjunto.Visible   = true;
            btnCargarMaterialAdjunto.Visible    = true;
            btnEliminarMaterialAdjunto.Visible  = false;
            this.MaterialAdjuntoName            = null;
            this.MaterialAdjuntoPath            = null;
            this.MaterialAdjuntoCargado         = false;

            btnAdjuntoExtra.Visible             = false;
            btnAdjuntoExtra.Text                = string.Empty;


        }
        public void loadMaterialAdjunto()
        {
            this.materialAdjunto.Visible            = HabilitarMateriales;
            this.fileUploadMaterialAdjunto.Visible  = HabilitarMateriales;
            this.btnCargarMaterialAdjunto.Visible   = HabilitarMateriales;
            this.btnEliminarMaterialAdjunto.Enabled = HabilitarMateriales;
            this.txtLinkOneDrive.Enabled            = HabilitarMateriales;

            if (!String.IsNullOrEmpty(this.MaterialAdjuntoPath))
            {
                this.materialAdjunto.Visible         = true;
                this.MaterialAdjuntoCargado         = true;
                btnEliminarMaterialAdjunto.Visible  = true;
                btnCargarMaterialAdjunto.Visible    = false;
                fileUploadMaterialAdjunto.Visible   = false;
                Throbber.Visible                    = false;

                btnAdjuntoExtra.Visible             = true;
                btnAdjuntoExtra.Text                = TruncarArchivo(this.MaterialAdjuntoName, 40);
                btnAdjuntoExtra.NavigateUrl         = BuildExtracurricularUrl(this.MaterialAdjuntoPath, null);
                btnAdjuntoExtra.ToolTip             = this.MaterialAdjuntoName;
                lblMesajeCargarArchivo.Visible      = false;
            }
        }

        protected void btnCargarMaterialAdjunto_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(this.MaterialAdjuntoPath))
            {
                this.AlertMaterialAdjuntoVisible    = false;
                this.MaterialAdjuntoCargado         = true;
                btnEliminarMaterialAdjunto.Visible  = true;
                btnCargarMaterialAdjunto.Visible    = false;
                fileUploadMaterialAdjunto.Visible   = false;
                Throbber.Visible                    = false;

                btnAdjuntoExtra.Visible             = true;
                btnAdjuntoExtra.Text                = TruncarArchivo(this.MaterialAdjuntoName, 40);
                btnAdjuntoExtra.NavigateUrl         = BuildExtracurricularUrl(this.MaterialAdjuntoPath, null);
                btnAdjuntoExtra.ToolTip             = this.MaterialAdjuntoName;
                lblMesajeCargarArchivo.Visible      = false;
            }
            else 
            {
                this.AlertMaterialAdjuntoVisible = true;
            }
        }

        protected string BuildExtracurricularUrl(object path, object IdEnvio)
        {
            string url = null;
            if (path != null)
            {
                FileInfo file   = new FileInfo(path.ToString());
                var filename    = _zipManager.ConvertirCaracteresInvalidos(file.Name);
                path            = file.DirectoryName + Path.DirectorySeparatorChar + filename;
                url             = ConfigurationManager.AppSettings["URL_ABRIR_ARCHIVO"] + "op=nuevo&path=" + path.ToString();

            }

            if (IdEnvio != null)
            {
                url = ConfigurationManager.AppSettings["URL_ABRIR_ARCHIVO"] + "op=extracurricular&id=" + IdEnvio.ToString();
            }
            return url;
        }

        

        protected string BuildUrl(object path, object IdSiplac,object origen, object tipo)
        {
            string url = null;
            if (path != null)
            {
                FileInfo file = new FileInfo(path.ToString());
                var filename = _zipManager.ConvertirCaracteresInvalidos(file.Name);
                path = file.DirectoryName + Path.DirectorySeparatorChar + filename;
                url = ConfigurationManager.AppSettings["URL_ABRIR_ARCHIVO"] +"op=nuevo&path="+ path.ToString();
                
            }
            else {
                if (origen.ToString() == "IESE" && (tipo.ToString() == "Nota Técnica" || tipo.ToString() == "Caso"))
                {
                    var pathIESE = System.Configuration.ConfigurationManager.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE_APERTURA"] + "BAJAR  MATERIAL  DEL  IESE" + ".pdf";
                    if (File.Exists(pathIESE))
                    {
                        url = ConfigurationManager.AppSettings["URL_ABRIR_ARCHIVO"] + "op=iese&id=" + "BAJAR  MATERIAL  DEL  IESE";
                    }
                    else
                    {
                        url = String.Empty;
                    }
                    
                }
                else
                { 
                url = ConfigurationManager.AppSettings["URL_ABRIR_ARCHIVO"]+ "op=original&id=" + IdSiplac.ToString();
                }
            }
            return url;
        }

        protected string GetAttachName(object newAttach, object originalAttach, object origen,object codigo){
            if (origen != null)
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
            return null;
        }

        protected string GetTooltip(object newAttach, object originalAttach, object origen, object codigo)
        {
            if (origen != null) {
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
            return null;
        }
        protected string TruncarLabel(object text,int c) {
            if (text != null) {
                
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

        protected bool CheckSinMaterial(object actividades) {
            if (this.Solapa == TipoSolapa.MaterialEnClase){
                var a = (List<Actividad>)actividades;
                return !a.Any(ac => ac.MaterialesEnClase.Any());
            }
            else {
                var a = (List<Actividad>)actividades;
                return !a.Any(ac => ac.MaterialesEnCarpeta.Any());
            }

        }
    }
}
