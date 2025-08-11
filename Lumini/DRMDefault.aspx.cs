using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Lumini.BusinessLogic.Envios;
using System.Collections;
using Lumini.Controles.MaterialDigital;
using Lumini.Controles.DRM;
using Lumini.BusinessEntities.Envios;
using System.Text;
using System.Web.Services;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;
using System.IO;
using iTextSharp.text.pdf;

namespace Lumini
{
    public partial class DRMDefault : PageControllers.MaterialDigitalDefaultControler
    { 
        private const string MENSAJE_FECHA_HEADER = "Advertencia";
        private const string MENSAJE_TERMINADO = "No es posible crear un envío para el módulo seleccionado. Es necesario que todos los bloques del módulo se encuentren Terminados";
        private const string MENSAJE_ERROR_GUARDADO = "Error al intentar guardar el envío";
        private const string MENSAJE_ERROR_HEADER = "Error";
        private const string MENSAJE_ADVERTENCIA = "Advertencia";
        private const string MENSAJE_DESTINATARIOS_CREDENCIALES = "Advertencia: Todos los destinatarios deben tener tilde verde en Información Login. Caso contrario volver a correr el reporte Comprobar Usuarios para guardar el envío.";
        private const string MENSAJE_VERIFICAR_DESTINATARIO = "Advertencia: Todos los destinatarios deben estar en estado Verificado para guardar el envío.";
        private const string MENSAJE_VERIFICAR_ARCHIVOS = "Uno o mas materiales no tienen su archivo asociado. Verifique la columna \"Adjunto\"";
        private DropDownsBindMock _filterMockService        = new DropDownsBindMock();
        private EnviosMockService _enviosMockService        = new EnviosMockService();
        private ManagerEnviosMock _envioMockService         = new ManagerEnviosMock();
        private EnvioDRMManager _envioDRMManager            = new EnvioDRMManager();
        private MailDRMManager _mailManager                 = new MailDRMManager();
        private ZipDRMManager _zipManager                   = new ZipDRMManager();
        private AprobadorDRMManager _aprobadorDRMManager    = new AprobadorDRMManager();
        private ReflectionManager _reflectionManager        = new ReflectionManager();
        private DestinatarioDRMManager _destinatarioManager = new DestinatarioDRMManager();
        private SiplacManager _siplacService                = new SiplacManager();

        public int RequestEnvioID {
            get {
               
                    return Convert.ToInt32(Request.Params["id"]);
                
                
            }
            set { Request.Params["id"]=value.ToString();}
        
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

        private List<int> idsDrmManual
        {
            get { return (Session["drmmanual"] != null) ? ((List<int>)Session["drmmanual"]) : (new List<int>()); }
            set { Session.Add("drmmanual", value); }
        }

        public List<MaterialDRM> MaterialesAdjuntos
        {
            get { return (Session["materialesAdjuntosDRMSeleccionados"] != null) ? ((List<MaterialDRM>)Session["materialesAdjuntosDRMSeleccionados"]) : (new List<MaterialDRM>()); }
            set { Session.Add("materialesAdjuntosDRMSeleccionados", value); }
        }

        public static List<MaterialDRM> MaterialesSeleccionados
        {
            get { return (HttpContext.Current.Session["materialesDRMSeleccionados"] != null) ? ((List<MaterialDRM>)HttpContext.Current.Session["materialesDRMSeleccionados"]) : (new List<MaterialDRM>()); }
            set { HttpContext.Current.Session.Add("materialesDRMSeleccionados", value); }
        }


        public bool IsEnvioDRMPublishing
        {
            get
            {
                if (Session["IsEnvioDRMPublishing"] == null)
                {
                    Session["IsEnvioDRMPublishing"] = false;
                }
                return Convert.ToBoolean(Session["IsEnvioDRMPublishing"]);
            }
            set
            {
                Session["IsEnvioDRMPublishing"] = value;
            }
        }

        public string AttachFileName
        {

            get
            {
                if (Session["attachFileName"] == null)
                {
                    Session["attachFileName"] = string.Empty;
                }
                return Session["attachFileName"].ToString();
            }
            set
            {
                Session["attachFileName"] = value;
            }

        }

        public string AttachmentPath
        {

            get
            {
                if (Session["attachmentPath"] == null)
                {
                    Session["attachmentPath"] = string.Empty;
                }
                return Session["attachmentPath"].ToString();
            }
            set
            {
                Session["attachmentPath"] = value;
            }

        }

        public bool ArchivoGuardado
        {
            get
            {
                if (Session["archivoGuardado"] == null)
                {
                    Session["archivoGuardado"] = false;
                }
                return Convert.ToBoolean(Session["archivoGuardado"]);
            }
            set
            {
                Session["archivoGuardado"] = value;
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            HttpContext.Current.Response.Cache.SetNoStore();
            ((ScriptManager)Master.FindControl("ScriptManager1")).RegisterPostBackControl(this.grillaAprobadores);

            if (!IsPostBack) {

                this.MainDataSource     = null;
                MaterialesAdjuntos      = null;
                MaterialesSeleccionados = null;

                this.estadoEnvio.Visible                = false;
                grillaEnvio.HabilitarMateriales         = true;
                grillaDestinatarios.HabilitarMateriales = true;
                tabMail.Disabled                        = true;
                this.idsDrmManual                       = null;

                //Carga Edit
                if (this.RequestEnvioID != 0)
                {

                    this.AttachFileName = null;
                    this.AttachmentPath = null;
                    this.ArchivoGuardado = false;

                    this.MainDataSource = _envioDRMManager.Get(this.RequestEnvioID);
                    this.MainDataSource.UsuarioModificacion = Page.User.Identity.Name.Substring(Page.User.Identity.Name.IndexOf("\\") + 1);
                    
                    this.estadoEnvio.Visible    = true;
                    this.lblEstadoEnvio.Text    = this.MainDataSource.estado.Nombre;
                    this.lblIdEnvio.Text        = this.MainDataSource.IdEnvio.ToString();
                    this.txtFechaCaducidad.Text = this.MainDataSource.FechaCaducidad.ToString("dd/MM/yyyy");
                    this.txtDescripcion.Text    = this.MainDataSource.Descripcion.ToString();
                    this.txtCantCopias.Text     = this.MainDataSource.Copias.ToString();
                    tabMail.Disabled            = false;
                    this.idsDrmManual           = this.MainDataSource.Materiales.Select(i => i.IdSiplac).ToList();
                    
                    //Chequea estado anterior
                    if (this.MainDataSource.EstadoAnterior == (int)EnvioDRMManager.EstadoDRMEnvio.Rechazado || this.MainDataSource.IdEstado == (int)EnvioDRMManager.EstadoDRMEnvio.Rechazado)
                    {
                        grillaAprobadores.BtnAprobacionVisible(true);
                    }
                   
                    else if (this.MainDataSource.IdEstado == (int)EnvioDRMManager.EstadoDRMEnvio.AprobacionSolicitada)
                    {
                        grillaAprobadores.BtnAprobacionVisible(false);
                        grillaEnvio.HabilitarMateriales = false;
                        btnGuardar.Enabled = false;
                    }
                    else if (this.MainDataSource.IdEstado == (int)EnvioDRMManager.EstadoDRMEnvio.Enviado || this.MainDataSource.IdEstado == (int)EnvioDRMManager.EstadoDRMEnvio.Aprobado)
                    {
                        grillaAprobadores.BtnAprobacionVisible(false);
                        grillaAprobadores.BtnEnviarVisible(false);
                    }
                    else 
                    {
                        grillaAprobadores.BtnAprobacionVisible(true);
                        grillaAprobadores.BtnEnviarVisible(false);
                    }

                    //Es Envio de Publishing
                    if (this.MainDataSource.Destinatarios.First().UsuarioPublishing != null)
                    {
                        IsEnvioDRMPublishing = true;
                        this.txtCantCopias.Text = "0";
                        this.txtCantCopias.Enabled = false;
                        this.txtDescripcion.Enabled = false;
                        this.txtFechaCaducidad.Enabled = false;
                        grillaEnvio.HabilitarMateriales = false;
                    }
                    else
                        IsEnvioDRMPublishing = false;
          
                    lblAsunto.Text  = _mailManager.GetHead(false).Replace("|Descripcion|", this.MainDataSource.Descripcion);
                    txtBody.Text    = _mailManager.GetBody(false).Replace("|Descripcion|", this.MainDataSource.Descripcion);

                    //tabs.Attributes.Add("style", "display: block;");
                    lblPopUpText.Text = string.Empty;

                    grillaEnvio.FillData();
                    grillaEnvio.FillDataAdjuntos();
                   
                }
                 
            }

            grillaAprobadores.RefreshData(_aprobadorDRMManager.GetAprobadores());
            grillaAprobadores.OnAprobarButtonClicked     += new Controles.DRM.GrillaAprobadores.AprobarButtonClicked(solicitarAprobacion);
            grillaDestinatarios.OnAgregarButtonClicked   += new Controles.DRM.GrillaDestinatarios.AgregarButtonClicked(AgregarDestinatario);
            //tabsUpdatePanel.Update();
        }

        protected void AgregarDestinatario()
        {
            try
            {
                 ImportadorExcelManager _excelManager = new ImportadorExcelManager();
                 var list = _excelManager.GetUsuariosDRMByExcel(grillaDestinatarios.ExcelPath, this.MainDataSource.Destinatarios);
                 this.MainDataSource.Destinatarios       = this.MainDataSource.Destinatarios.Concat(list).ToList();

                 grillaDestinatarios.GrillaAgregadosBind();
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
            }
        }

        
        protected void solicitarAprobacion() 
        {

            try
            {
                if (grillaEnvio.AdjuntosReady)
                {
                    if (!this.MainDataSource.Destinatarios.Any(d => !d.Usuario.UserName.ToLower().Equals(System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().ToLower() + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToString().ToLower())))
                        throw new InvalidDataException("Debe cargar al menos un Destinatario en el envío además del usuario Material Académico.");
                    
                    _guardarEnvio();

                     _envioDRMManager.SolicitarAprobacion(this.MainDataSource, Page.User.Identity.Name.Substring(Page.User.Identity.Name.IndexOf("\\") + 1));
                    Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["HOME_PAGE"], false);

                }
                else 
                {
                    lblPopUpText.Text = MENSAJE_VERIFICAR_ARCHIVOS;
                    lblPopUpHeader.Text = MENSAJE_ADVERTENCIA;
                    popUpButton_Click(popUpButton, new EventArgs());
                    popUpUpdatePanel.Update();
                }
            }
            catch (InvalidDataException ex)
            {
                MostrarAlerta(ex.Message);
                return;
            }
            catch (FormatException ex)
            {
                lblPopUpTextADError.Text = ex.Message;
                lblPopUpHeaderADError.Text = MENSAJE_ADVERTENCIA;
                popUpADButton_Click(popUpADButton, new EventArgs());
                popUpUpdatePanel.Update();

            }
            catch (ArgumentNullException ex)
            {
                lblPopUpText.Text = ex.Message;
                lblPopUpHeader.Text = MENSAJE_ERROR_HEADER;
                popUpButton_Click(popUpButton, new EventArgs());
                popUpUpdatePanel.Update();
            }

            catch (Exception ex) {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Estado_AprobacionSolicitada);
               
                popUpButton_Click(popUpButton, new EventArgs());
                lblPopUpText.Text = ex.Message;
                lblPopUpHeader.Text = MENSAJE_ERROR_HEADER;
                popUpUpdatePanel.Update();
            
            }

            
        }


        [WebMethod]
        public static void ImportarMA()
        {
            try
            {
                Lumini.Controles.DRM.GrillaEnvio._ImportarMaterialAcademicoSeleccionados();
             
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            guardarEnvio();
        }

        private void _guardarEnvio()
        {

            try
            {

                EnvioDRMManager _envioDrmManager = new EnvioDRMManager();

                if (MaterialesSeleccionados.Count() <= 0 && MaterialesAdjuntos.Count() <= 0)
                    throw new InvalidDataException("Debe cargar al menos un material en el envío.");

                if (!this.MainDataSource.Destinatarios.Any(dp => dp.UsuarioPublishing != null))
                {
                    if (!this.MainDataSource.Destinatarios.Any(d => d.Usuario.UserName.ToLower().Equals(System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().ToLower() + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToString().ToLower())))
                    {
                        DestinatarioDRM destinatario = new DestinatarioDRM();

                        destinatario.Usuario.Apellido = "Académico";
                        destinatario.Usuario.Nombre = "Material";
                        destinatario.Usuario.SegundoNombre = String.Empty;
                        destinatario.Usuario.Email = System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().ToLower() + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToString().ToLower();
                        destinatario.Usuario.UserName = System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().ToLower() + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToString().ToLower();

                        destinatario.enviado = false;
                        destinatario.Activo = true;

                        this.MainDataSource.Destinatarios.Add(destinatario);
                    }
                }

                //Valido si los materiales tienen archivo o link asociado
                foreach (MaterialDRM material in MaterialesSeleccionados)
                {
                    if (String.IsNullOrEmpty(material.LinkSingleClick) && material.IsDeletingFile && material.ReferenciaAlDocumento == null && material.NombreAdjunto == null && material.AdjuntoOriginal == null)
                        throw new InvalidDataException("El material " + TruncarArchivo(material.Titulo) + " no contiene archivo o link asociado.");
                }

                foreach (DestinatarioDRM destinatario in this.MainDataSource.Destinatarios.Where(des => des.Usuario != null))
                    if (this.MainDataSource.Destinatarios.Where(d => d.Usuario.Email == destinatario.Usuario.Email).Count() > 1)
                        throw new InvalidDataException("El destinatario " + destinatario.Usuario.Email + " se encuentra duplicado.");
                
                this.MainDataSource.FechaCaducidad      = DateTime.Parse(txtFechaCaducidad.Text);
                this.MainDataSource.Copias              = int.Parse(txtCantCopias.Text);
                this.MainDataSource.Descripcion         = txtDescripcion.Text;
                this.MainDataSource.Materiales          = MaterialesSeleccionados;
                this.MainDataSource.MaterialAdjuntos    = MaterialesAdjuntos;
                this.MainDataSource.UsuarioCreacion     = Page.User.Identity.Name.Substring(Page.User.Identity.Name.IndexOf("\\") + 1);

                _envioDrmManager.InsertOrUpdate(this.MainDataSource, true, true);

                this.idsDrmManual = null;
            }
            catch (Exception ex)
            {
                throw;
            }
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

        protected void guardarEnvio()
        {
            try
            {
                _guardarEnvio();

                Response.RedirectLocation = "DRMDefault.aspx";
                Response.Redirect("./DRMDefault.aspx?id=" + this.MainDataSource.IdEnvio, false);


            }
            catch (InvalidDataException ex)
            {
                MostrarAlerta(ex.Message);
                return;
            }
            catch (FormatException ex)
            {

                lblPopUpTextADError.Text = ex.Message;
                lblPopUpHeaderADError.Text = MENSAJE_ADVERTENCIA;
                popUpADButton_Click(popUpADButton, new EventArgs());
                popUpUpdatePanel.Update();

            }
            catch (ArgumentNullException ex)
            {
                lblPopUpText.Text = ex.Message;
                lblPopUpHeader.Text = MENSAJE_ERROR_HEADER;
                popUpButton_Click(popUpButton, new EventArgs());
                popUpUpdatePanel.Update();
            }
            catch (Exception ex)
            {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.DRM, BusinessLogic.Enumeraciones.Modulos.Guardar);

                lblPopUpText.Text = MENSAJE_ERROR_GUARDADO;
                lblPopUpHeader.Text = MENSAJE_ERROR_HEADER;
                popUpButton_Click(popUpButton, new EventArgs());
                popUpUpdatePanel.Update();
            }
        }

      
        protected void popUpButton_Click(object sender, EventArgs e)
        {
            popUpExtender.Show();
        }
        protected void popUpADButton_Click(object sender, EventArgs e)
        {
            popUpADErrorExtender.Show();
        }

        protected void popUpADButtonClose_Click(object sender, EventArgs e) {
            Response.RedirectLocation = "DRMDefault.aspx";
            Response.Redirect("./DRMDefault.aspx?id=" + this.MainDataSource.IdEnvio, false);
        }

        private Control control;
        private void FindControlRecursive(IEnumerable controls, string id)
        {
            if (control != null)
                return;

            foreach (Control c in controls)
            {
                if (c.ID == id)
                {
                    control = c;
                    break;
                }
                else 
                {
                    FindControlRecursive(c.Controls, id);
                }
            }
        }
   
        protected void btnNuevo_Click(object sender, EventArgs e) {

            Response.Redirect("~/DRMDefault.aspx", true);
        }



        protected void fileUploadMaterialExterno_Complete(object sender, EventArgs e)
        {

            if (!this.ArchivoGuardado)
            {
                this.ArchivoGuardado = true;
                this.AttachFileName = fileUploadMaterialExterno.FileName;
                var ext = System.IO.Path.GetExtension(fileUploadMaterialExterno.FileName);
                var fname = System.IO.Path.GetFileNameWithoutExtension(fileUploadMaterialExterno.FileName);
                fname = _zipManager.ConvertirCaracteresInvalidos(fname);
                var fileToSave = fname + "_" + Guid.NewGuid() + ext;
                this.AttachmentPath = System.Web.Configuration.WebConfigurationManager.AppSettings["TEMP_PATH"].ToString() + fileToSave;
                fileUploadMaterialExterno.PostedFile.SaveAs(this.AttachmentPath);
            }
            else
            {
                this.ClearFileUpload(sender as Control);
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            control = null;
            FindControlRecursive(Page.Controls, "grillaEnvio");
            if (control != null)
            {
                if (this.AttachFileName != string.Empty)
                {

                    var grilla = control as Lumini.Controles.DRM.GrillaEnvio;

                    var material = MaterialesSeleccionados[Convert.ToInt32(grilla.AttachmentRow)];


                    //open pdf temp
                    byte[] _rbuffer;
                    FileStream _fileDoc = new FileStream(this.AttachmentPath, FileMode.Open, FileAccess.ReadWrite);
                    PdfReader reader = new PdfReader(_fileDoc);
                    _fileDoc.Close();

                    if (reader.IsEncrypted())
                    {
                        MostrarAlerta("No se puede adjuntar el archivo porque el mismo se encuentra protegido.");
                        return;
                    }

                    _fileDoc = new FileStream(this.AttachmentPath, FileMode.Open, FileAccess.ReadWrite);
                    _rbuffer = new byte[_fileDoc.Length];
                    _fileDoc.Read(_rbuffer, 0, (_rbuffer.Length));

                    _fileDoc.Close();

                    material.NombreAdjunto = this.AttachFileName;
                    material.ReferenciaAlDocumento = this.AttachmentPath;
                    material.Documento = _rbuffer;
                    material.IsDeletingFile = false;
                    grilla.AttachmentGrid = null;
                    grilla.AttachmentRow = null;
                    this.AttachFileName = null;
                    this.AttachmentPath = null;
                    btnUpload.Enabled = false;
                    lblUploadMessage.Attributes.Remove("display");
                    grilla.RefreshData();
                }
            }

        }

        protected void btnfuCancel_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists(this.AttachmentPath))
            {
                System.IO.File.Delete(this.AttachmentPath);
            }
        }
        private void ClearFileUpload(Control control)
        {
            this.ArchivoGuardado = false;
            for (var i = 0; i < Session.Keys.Count; i++)
            {
                if (Session.Keys[i].Contains(control.ClientID))
                {
                    Session.Remove(Session.Keys[i]);
                    break;
                }
            }
        }
        
    }
}
