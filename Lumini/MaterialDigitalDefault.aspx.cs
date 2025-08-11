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
using Lumini.BusinessEntities.Envios;
using System.Text;

namespace Lumini
{
    public partial class MaterialDigitalDefault : PageControllers.MaterialDigitalDefaultControler
    { 
        private const string MENSAJE_FECHA = "No es posible crear un envío para el módulo seleccionado. Es necesario que la fecha actual este entre la FIM y FEM del módulo";
        private const string MENSAJE_ENVIO_EXISTENTE = "No es posible crear mas de un envío para el Programa y Módulo/Materia";
        private const string MENSAJE_FECHA_HEADER = "Advertencia";
        private const string MENSAJE_TERMINADO = "No es posible crear un envío para el módulo seleccionado. Es necesario que todos los bloques del módulo se encuentren Terminados";
        private const string MENSAJE_ERROR_GUARDADO = "Error al intentar guardar el envío";
        private const string MENSAJE_ERROR_HEADER = "Error";
        private const string MENSAJE_ADVERTENCIA = "Advertencia";
        private const string MENSAJE_DESTINATARIOS_CREDENCIALES = "Advertencia: Todos los destinatarios deben tener tilde verde en Información Login. Caso contrario volver a correr el reporte Comprobar Usuarios para guardar el envío.";
        private const string MENSAJE_VERIFICAR_DESTINATARIO = "Advertencia: Todos los destinatarios deben estar en estado Verificado para guardar el envío.";
        private const string MENSAJE_VERIFICAR_ARCHIVOS = "Uno o mas materiales no tienen su archivo asociado. Verifique la columna \"Adjunto\"";
        private DropDownsBindMock _filterMockService = new DropDownsBindMock();
        private EnviosMockService _enviosMockService = new EnviosMockService();
        private ManagerEnviosMock _envioMockService = new ManagerEnviosMock();
        private EnvioManager _envioManager = new EnvioManager();
        private MailManager _mailManager = new MailManager();
        private ZipManager _zipManager = new ZipManager();
        private AprobadorManager _aprobadorManager = new AprobadorManager();
        private ReflectionManager _reflectionManager = new ReflectionManager();
        private DestinatarioManager _destinatarioManager = new DestinatarioManager();
        private SiplacManager _siplacService = new SiplacManager();

        public int RequestEnvioID {
            get {
               
                    return Convert.ToInt32(Request.Params["id"]);
                
                
            }
            set { Request.Params["id"]=value.ToString();}
        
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

        public bool ArchivoGuardado {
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

        public Envio EnvioSource {
            get
            {
                if (Session["envioSource"] == null)
                {
                    Session["envioSource"] = false;
                }
                return Session["envioSource"] as Envio;
            }
            set
            {
                Session["envioSource"] = value;
            }
        }

        


        protected void Page_Load(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            HttpContext.Current.Response.Cache.SetNoStore();
            ((ScriptManager)Master.FindControl("ScriptManager1")).RegisterPostBackControl(this.grillaAprobadores);

            if (!IsPostBack) {
                this.AttachFileName = null;
                this.AttachmentPath = null;
                this.ArchivoGuardado = false;
                grillaEnvio.MaterialAdjuntoPath = null;
                grillaEnvio.MaterialAdjuntoName = null;
                grillaEnvio.MaterialAdjuntoCargado = false;
                grillaEnvio.LinkOneDrive = null;
                grillaEnvio.UrlAulaVirtual = null;
                grillaEnvio.PasswordAulaVirtual = null;


                grillaMaterialEnClases.MaterialAdjuntoPath = null;
                grillaMaterialEnClases.MaterialAdjuntoName = null;
                grillaMaterialEnClases.MaterialAdjuntoCargado = false;
                grillaMaterialEnClases.LinkOneDrive = null;
                grillaMaterialEnClases.UrlAulaVirtual = null;
                grillaMaterialEnClases.PasswordAulaVirtual = null;
                //Carga Edit
                if (this.RequestEnvioID != 0) {
                    
                    this.MainDataSource = _envioManager.Get(this.RequestEnvioID);
                    this.MainDataSource.UsuarioModificacion = Page.User.Identity.Name.Substring(Page.User.Identity.Name.IndexOf("\\") + 1);
                    if (String.IsNullOrEmpty(this.MainDataSource.MaterialExtracurricular.ReferenciaAlDocumento)){
                        grillaEnvio.AlertMaterialAdjuntoVisible = true;
                    }
                    pnlFiltros.SetValoresDropDowns(this.MainDataSource.LineaPrograma, this.MainDataSource.TipoPrograma, this.MainDataSource.Edicion, this.MainDataSource.Programa, this.MainDataSource.Modulo, this.MainDataSource.Materia);
                    this.estadoEnvio.Visible = true;
                    this.lblEstadoEnvio.Text = this.MainDataSource.estado.Nombre;
                    this.lblIdEnvio.Text = this.MainDataSource.IdEnvio.ToString();
                    this.lblMuestraen.Text = this.MainDataSource.GetDescripcionCampusVirtual;
                    grillaEnvio.HabilitarMateriales = true;
                    grillaMaterialEnClases.HabilitarMateriales = true;
                    //Chequea estado anterior
                    if (this.MainDataSource.EstadoAnterior == (int)EnvioManager.EstadoEnvio.RechazadoPorCalidad||this.MainDataSource.IdEstado==(int)EnvioManager.EstadoEnvio.RechazadoPorCalidad) {
                        grillaAprobadores.BtnAprobacionVisible(false);
                        grillaAprobadores.BtnEnviarVisible(true);
                    }
                    else if (this.MainDataSource.IdEstado == (int)EnvioManager.EstadoEnvio.RechazadoPorGestionDeCambio && (this.MainDataSource.EstadoAnterior == (int)EnvioManager.EstadoEnvio.PreAprobacionSolicitada || this.MainDataSource.EstadoAnterior == (int)EnvioManager.EstadoEnvio.AprobacionSolicitada))
                    {
                        grillaAprobadores.BtnAprobacionVisible(true);
                        grillaAprobadores.BtnEnviarVisible(false);
                    }
                    else if (this.MainDataSource.IdEstado == (int)EnvioManager.EstadoEnvio.RechazadoPorGestionDeCambio && (this.MainDataSource.EstadoAnterior == (int)EnvioManager.EstadoEnvio.AprobadoPorCalidad || this.MainDataSource.EstadoAnterior == (int)EnvioManager.EstadoEnvio.RevisadoPorCalidad))
                    {
                        grillaAprobadores.BtnAprobacionVisible(false);
                        grillaAprobadores.BtnEnviarVisible(true);
                    }
                    else if (this.MainDataSource.IdEstado == (int)EnvioManager.EstadoEnvio.AprobacionSolicitada || this.MainDataSource.IdEstado == (int)EnvioManager.EstadoEnvio.PreAprobacionSolicitada)
                    {
                        grillaAprobadores.BtnAprobacionVisible(false);
                        grillaAprobadores.BtnEnviarVisible(false);
                        grillaEnvio.HabilitarMateriales = false;
                        grillaMaterialEnClases.HabilitarMateriales = false;
                    }
                    else if (this.MainDataSource.IdEstado == (int)EnvioManager.EstadoEnvio.Enviado)
                    {
                        grillaAprobadores.BtnAprobacionVisible(false);
                        grillaAprobadores.BtnEnviarVisible(false);
                    }
                    else {
                        grillaAprobadores.BtnAprobacionVisible(true);
                        grillaAprobadores.BtnEnviarVisible(false);
                    }
                    //Carga Material Adjunto
                    grillaEnvio.MaterialAdjuntoCargado = true;
                    grillaEnvio.MaterialAdjuntoName = this.MainDataSource.MaterialExtracurricular.Nombre;
                    grillaEnvio.MaterialAdjuntoPath = this.MainDataSource.MaterialExtracurricular.ReferenciaAlDocumento;
                    grillaEnvio.loadMaterialAdjunto();

                    //Carga Body Mail
                    var materiaText = this.MainDataSource.IdMateria == -1 ? string.Empty : "- " + this.MainDataSource.Materia;

                    lblAsunto.Text = _mailManager.GetHead(false).Replace("|Programa|", this.MainDataSource.Programa).Replace("|Modulo|", this.MainDataSource.Modulo) + materiaText;
                    txtBody.Text = _mailManager.GetBody(false).Replace("|Programa|", this.MainDataSource.Programa).Replace("|Modulo|", this.MainDataSource.Modulo);

                    tabs.Attributes.Add("style", "display: block;");
                    lblPopUpText.Text = string.Empty;

                    grillaEquipos.RefreshData();
                    grillaEnvio.RefreshData();
                    grillaMaterialEnClases.RefreshData();
                    grillaDestinatarios.RefreshData();
                    grillaDestinatarios.GrillaAgregadosBind();
                    grillaAprobadores.RefreshData(_aprobadorManager.GetAprobadores());
                    pnlFiltros.BtnGuardarVisible = true;
                    
                }
         }
            pnlFiltros.OnMostrarButtonClicked += new Controles.MaterialDigital.FiltrosEnvio.MostrarButtonClicked(mostrarDatos);
            pnlFiltros.OnGuardarButtonClicked += new Controles.MaterialDigital.FiltrosEnvio.GuardarButtonClicked(guardarEnvio);
            grillaAprobadores.OnAprobarButtonClicked += new Controles.MaterialDigital.GrillaAprobadores.AprobarButtonClicked(solicitarAprobacion);
            grillaAprobadores.OnEnviarButtonClicked += new Controles.MaterialDigital.GrillaAprobadores.EnviarButtonClicked(revisadoPorCalidad);
        }
        protected void revisadoPorCalidad()
        {
            try
            {
                this.MainDataSource.MaterialExtracurricular.ReferenciaAlDocumento = grillaEnvio.MaterialAdjuntoPath;
                this.MainDataSource.MaterialExtracurricular.Nombre = grillaEnvio.MaterialAdjuntoName;
                _envioManager.RevisadoPorCalidad(this.MainDataSource, Page.User.Identity.Name);
                Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["HOME_PAGE"], false);
            }
            catch (Exception ex)
            {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace),BusinessLogic.Enumeraciones.Procesos.MaterialDigital,BusinessLogic.Enumeraciones.Modulos.Estado_RevisadoPorCalidad);
                popUpButton_Click(popUpButton, new EventArgs());
                lblPopUpText.Text = ex.Message;
                lblPopUpHeader.Text = MENSAJE_ERROR_HEADER;
                popUpUpdatePanel.Update();

            }
        
        }
        protected void solicitarAprobacion() 
        {

            try
            {
                if (grillaEnvio.AdjuntosReady)
                {
                    if (this.MainDataSource.IdEnvio == -1)
                    {
                        this.MainDataSource.MaterialExtracurricular = new MaterialExtracurricular()
                        {
                            ReferenciaAlDocumento = grillaEnvio.MaterialAdjuntoPath,
                            Nombre = grillaEnvio.MaterialAdjuntoName
                        };
                    }
                    else
                    {
                        this.MainDataSource.MaterialExtracurricular.ReferenciaAlDocumento = grillaEnvio.MaterialAdjuntoPath;
                        this.MainDataSource.MaterialExtracurricular.Nombre = grillaEnvio.MaterialAdjuntoName;
                    }

                    if (!this.MainDataSource.Destinatarios.Where(d => d.ADNickName != null).Any(d => d.ADNickName.ToLower().Equals(System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().ToLower())))
                    {
                        var mDigitalUser = new Destinatario { Activo = true, ADNickName = System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD"].ToString().ToLower(), Apellido = "Académico", Nombre = "Material", SegundoNombre = String.Empty, EsOrigenCRM = false, EmailVerificado = true, EMail = "materialacademico" + System.Configuration.ConfigurationManager.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToString().ToLower() };
                        new ReflectionManager().setId(mDigitalUser, "Documento", System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD_DNI"].ToString());
                        new ReflectionManager().setId(mDigitalUser, "TipoDocumento", System.Configuration.ConfigurationManager.AppSettings["USUARIO_CALIDAD_TIPO_DNI"].ToString());
                        this.MainDataSource.Destinatarios.Add(mDigitalUser);
                    }
                            
                    _envioManager.SolicitarAprobacion(this.MainDataSource, Page.User.Identity.Name.Substring(Page.User.Identity.Name.IndexOf("\\") + 1));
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

        protected void guardarEnvio(FiltroEnvioWrapper filtros)
        {
            if (this.MainDataSource.IdEnvio == -1)
            {
                this.MainDataSource.MaterialExtracurricular = new MaterialExtracurricular()
                {
                    ReferenciaAlDocumento = grillaEnvio.MaterialAdjuntoPath,
                    Nombre = grillaEnvio.MaterialAdjuntoName
                };
            }
            else
            {
                this.MainDataSource.MaterialExtracurricular.ReferenciaAlDocumento = grillaEnvio.MaterialAdjuntoPath;
                this.MainDataSource.MaterialExtracurricular.Nombre = grillaEnvio.MaterialAdjuntoName;
            }

            //Se agrega la funcionalidad de Link a OneDrive
            this.MainDataSource.LinkOneDrive = ((grillaEnvio.LinkOneDrive != null) ? grillaEnvio.LinkOneDrive.Trim() : string.Empty);
            this.MainDataSource.UrlAulaVirtual = ((grillaEnvio.UrlAulaVirtual != null) ? grillaEnvio.UrlAulaVirtual.Trim() : string.Empty);
            this.MainDataSource.PasswordAulaVirtual = ((grillaEnvio.PasswordAulaVirtual != null) ? grillaEnvio.PasswordAulaVirtual.Trim() : string.Empty);

            try
            {
                EnvioManager _envioManager = new EnvioManager();

                _envioManager.InsertOrUpdate(this.MainDataSource, true, true);

                //_envioManager.EnRevision(this.MainDataSource,Page.User.Identity.Name);
                Response.RedirectLocation = "MaterialDigitalDefault.aspx";
                Response.Redirect("./MaterialDigitalDefault.aspx?id=" + this.MainDataSource.IdEnvio, false);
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
            catch (ArgumentException ex)
            {
                lblPopUpText.Text = ex.Message;
                lblPopUpHeader.Text = MENSAJE_ERROR_HEADER;
                popUpButton_Click(popUpButton, new EventArgs());
                popUpUpdatePanel.Update();
            }
            catch (Exception ex)
            {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Guardar);

                lblPopUpText.Text = MENSAJE_ERROR_GUARDADO;
                lblPopUpHeader.Text = MENSAJE_ERROR_HEADER;
                popUpButton_Click(popUpButton, new EventArgs());
                popUpUpdatePanel.Update();
            }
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

        protected void mostrarDatos(FiltroEnvioWrapper filtros, DateTime moduloFIM, DateTime moduloFEM)
        {
            try
            {
                
                if (!_envioManager.EnvioExistente(filtros.ProgramaId, filtros.ModuloId, filtros.MateriaId == 0 ? -1 : filtros.MateriaId))
                {
                    if (moduloFIM <= DateTime.Now.Date && moduloFEM >= DateTime.Now.Date)
                    {
                        
                        var currentEnvio = _envioManager.Get(filtros.LineaProgramaId, filtros.ProgramaId, filtros.EdicionId, filtros.ModuloId, filtros.MateriaId == 0 ? -1 : filtros.MateriaId);
                        this.MainDataSource = currentEnvio;
                        this.MainDataSource.IdLineaPrograma = filtros.LineaProgramaId;
                        this.MainDataSource.IdTipoPrograma = filtros.TipoProgramaId;
                        this.MainDataSource.IdPrograma = filtros.ProgramaId;
                        this.MainDataSource.Edicion = filtros.Edicion;
                        this.MainDataSource.IdModulo = filtros.ModuloId;
                        this.MainDataSource.IdMateria = filtros.MateriaId == 0 ? -1 : filtros.MateriaId;
                        this.MainDataSource.Materia = filtros.MateriaId == 0 ? string.Empty : filtros.Materia;
                        this.MainDataSource.Programa = filtros.Programa;
                        this.MainDataSource.Modulo = filtros.Modulo;
                        this.MainDataSource.TipoPrograma = filtros.TipoPrograma;
                        this.MainDataSource.LineaPrograma = filtros.LineaPrograma;
                        this.MainDataSource.UsuarioCreacion = Page.User.Identity.Name.Substring(Page.User.Identity.Name.IndexOf("\\") + 1);
                        this.MainDataSource.CampusVirtual = filtros.CampusVirtual;
                        this.MainDataSource.UnicoModulo = _envioManager.PrimerEnvioPrograma(this.MainDataSource.IdPrograma);
                        this.MainDataSource.UrlAulaVirtual = filtros.UrlAulaVirtual;
                        this.MainDataSource.PasswordAulaVirtual = filtros.PasswordAulaVirtual;

                      var bloquesPorFecha = currentEnvio.GetBloquesPorFecha();
                        if (!bloquesPorFecha.Any(lb => lb.Bloques.Any(b => b.Terminado == false)))
                        {
                            //Carga texto de Mail
                            var materiaText = filtros.MateriaId == 0 ? string.Empty : "-" + filtros.Materia;
                            lblAsunto.Text = _mailManager.GetHead(false).Replace("|Programa|",filtros.Programa).Replace("|Modulo|",filtros.Modulo) + materiaText;
                            txtBody.Text = _mailManager.GetBody(false).Replace("|Programa|", filtros.Programa).Replace("|Modulo|",filtros.Modulo);

                            tabs.Attributes.Add("style", "display: block;");
                            lblPopUpText.Text = string.Empty;

                            //Bindea User Controls
                            grillaEnvio.RefreshData();
                            grillaEquipos.RefreshData();
                            grillaMaterialEnClases.RefreshData();
                            grillaDestinatarios.RefreshData();
                            grillaDestinatarios.GrillaAgregadosBind();
                            grillaAprobadores.RefreshData(_aprobadorManager.GetAprobadores());
                            pnlFiltros.BtnGuardarVisible = true;

                        }
                        else
                        {
                            pnlFiltros.BtnGuardarVisible = false;
                            popUpButton_Click(popUpButton, new EventArgs());
                            lblPopUpText.Text = MENSAJE_TERMINADO;
                            lblPopUpHeader.Text = MENSAJE_FECHA_HEADER;
                            tabs.Attributes.Add("style", "display:none;");

                        }

                    }
                    else
                    {
                        pnlFiltros.BtnGuardarVisible = false;
                        popUpButton_Click(popUpButton, new EventArgs());
                        lblPopUpText.Text = MENSAJE_FECHA;
                        lblPopUpHeader.Text = MENSAJE_FECHA_HEADER;
                        tabs.Attributes.Add("style", "display:none;");

                    }
                }
                else
                {
                    pnlFiltros.BtnGuardarVisible = false;
                    popUpButton_Click(popUpButton, new EventArgs());
                    lblPopUpText.Text = MENSAJE_ENVIO_EXISTENTE;
                    lblPopUpHeader.Text = MENSAJE_FECHA_HEADER;
                    tabs.Attributes.Add("style", "display:none;");
                }
                popUpUpdatePanel.Update();
                tabsUpdatePanel.Update();
            }
            catch (Exception ex) {
                Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.MostrarDatos);
                lblPopUpText.Text = ex.Message;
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
            Response.RedirectLocation = "MaterialDigitalDefault.aspx";
            Response.Redirect("./MaterialDigitalDefault.aspx?id=" + this.MainDataSource.IdEnvio, false);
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
        protected void fileUpload_Complete(object sender, EventArgs e) {
            if (!this.ArchivoGuardado)
            {
                this.ArchivoGuardado = true;
                this.AttachFileName = fileUploadMaterial.FileName;
                var ext = System.IO.Path.GetExtension(fileUploadMaterial.FileName);
                var fname = System.IO.Path.GetFileNameWithoutExtension(fileUploadMaterial.FileName);
                fname = _zipManager.ConvertirCaracteresInvalidos(fname);
                var fileToSave = fname + "_" + Guid.NewGuid() + ext;
                this.AttachmentPath = System.Web.Configuration.WebConfigurationManager.AppSettings["TEMP_PATH"].ToString() + fileToSave;
                fileUploadMaterial.PostedFile.SaveAs(this.AttachmentPath);
            }
            else
            {
                this.ClearFileUpload(sender as Control);
            }   
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            control = null;
            bool enClase = false;
            if (this.AttachmentActive == "MaterialAEnviar")
                FindControlRecursive(Page.Controls, "grillaEnvio");
            else {
                control = null;
                enClase = true;
                FindControlRecursive(Page.Controls, "grillaMaterialEnClases");
            }

            if (control != null)
            {
                if (this.AttachFileName != string.Empty)
                {
                    var grilla = control as GrillaEnvio;
                    var keyParts = grilla.AttachmentGrid.Split("|".ToCharArray());
                    int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
                    int bloqueIndex = Convert.ToInt32(keyParts[1]);
                    int actividadIndex = Convert.ToInt32(keyParts[2]);

                    var bloquesPorFecha = MainDataSource.GetBloquesPorFecha();

                    Material material = null;
                    if (enClase)
                        material = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnClase.ElementAt(Convert.ToInt32(grilla.AttachmentRow));
                    else
                        material = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnCarpeta.ElementAt(Convert.ToInt32(grilla.AttachmentRow));

                    material.NombreAdjunto = this.AttachFileName;
                    material.ReferenciaAlDocumento = this.AttachmentPath;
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

        protected void btnfuCancel_Click(object sender, EventArgs e) {
            if (System.IO.File.Exists(this.AttachmentPath)) {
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

        protected void btnNuevo_Click(object sender, EventArgs e) {
            Response.Redirect("~/MaterialDigitalDefault.aspx", false);
        }
        
    }
}
