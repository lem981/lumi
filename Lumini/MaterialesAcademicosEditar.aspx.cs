using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Security;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.PageControllers;
using Lumini.Interop;
using Lumini_PDF_Encryptation;
using System.IO;
using System.Globalization;
using Lumini.Interop.Exceptions;

namespace Lumini
{
    public partial class MaterialesAcademicosEditar : MaterialAcademicoControllers
    {
        #region Propiedades

        List<object> ControlesEdicion
        {
            get { return (List<object>)Session["ctrolEdicion"]; }
            set { Session.Add("ctrolEdicion", value); }
        }

        int ID
        {
            get { return (ViewState["ID"] != null) ? (int)ViewState["ID"] : 0; }
            set { ViewState["ID"] = value; }
        }


        bool esNuevo
        {
            get { return ID == 0; }
        }

        Modulos Modulo
        {
            get { return Modulos.MaterialesAcademicos; }
        }

        MaterialAcademico MaterialAcademicoOwner
        {
            get { return (MaterialAcademico)Session["materialAcad"]; }
            set { Session.Add("materialAcad", value); }
        }

        List<Persona> Personas
        {
            get { return (List<Persona>)Session["listaPersonas"]; }
            set { Session.Add("listaPersonas", value); }
        }

        bool cerrarAlSalir = false;

        List<int> IdMaterialesSeleccionados
        {
            get { return (List<int>)Session["idMS"]; }
            set { Session.Add("idMS", value); }
        }


        #endregion
        #region Eventos del Form

        #region Cabecera

        protected void Page_Load(object sender, EventArgs e)
        {
            chkAutorizacionUsoProf.CheckedChanged += new EventHandler(chkAutorizacionUsoProf_CheckedChanged);
            txtVersion.Attributes.Add("onkeydown", string.Format("return checkShortcut('{0}')", txtVersion.ClientID));
            btnAuditoria.Attributes.Add("OnClick", string.Format("btnAuditoria_click('{0}','{1}')", Request.QueryString[EnumQueryStringPatameters.id.ToString()], IframeAudirotia.ClientID));
            btnConfirmarVersionado.Click += new EventHandler(btnConfirmarVersionado_Click);
            try
            {

                //Se carga el menú y se valida el acceso al formulario
                LoadSecurity(HttpContext.Current.User.Identity.Name);

                Inicializacion();
                if (esNuevo)
                    chkComercializable.Checked = true;

                EstablecerSeguridad();

                ValidarControlesPorCodigo();
                if (!IsPostBack && Request.QueryString[EnumQueryStringPatameters.isMaterialVersionado.ToString()] == null)
                    AsignarCodigoMA(txtCodigo, ddlTipoMaterial, ddlOrigen, ddlIdioma, lstAreasAcademicasAsignados, MaterialAcademicoOwner);


                if (!IsPostBack && Request.QueryString[EnumQueryStringPatameters.isReload.ToString()] != null)
                {
                    if (MaterialAcademicoOwner.DocumentoPDF == null)
                        MostrarAlerta("El Material se guardo con exito");
                    else
                    {
                        if (MaterialAcademicoOwner.Activo)
                            MostrarAlerta("El Material se guardo con exito. Por favor revise el PDF que ha generado");
                        else
                            MostrarAlerta("El Material se guardo con exito");
                    }
                }

            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }

            if (!IsPostBack)
            {

                if (!Validar_Teaching_Note(MaterialAcademicoOwner)) //No mover esta linea dejarla donde esta!!!!!!!!!!!!!!!!!
                {
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.Redirect("./SinAcceso.aspx?msg=1", false);
                }
            }

            AplicarSeguridadEdicion(ControlesEdicion, MaterialAcademicoOwner);

            if (Request.QueryString[EnumQueryStringPatameters.isMaterialDuplicado.ToString()] != null || Request.QueryString[EnumQueryStringPatameters.isMaterialVersionado.ToString()] != null)
            {
                txtCodigo.ReadOnly = (new OrigenManejador()).IsOrigenIAE(MaterialAcademicoOwner.IdOrigen);
            }
            else
            {
                if (ID > 0)
                {
                    txtCodigo.ReadOnly = (new OrigenManejador()).IsOrigenIAE(MaterialAcademicoOwner.IdOrigen);
                }
            }
        }


        void btnConfirmarVersionado_Click(object sender, EventArgs e)
        {
            try
            {
                ModalPopupMessageConBox.Hide();
                Grabar();
                VolverAListado();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.Alta, Modulos.MaterialAcademico);
                MostrarAlerta(ex.Message);
            }
        }

        #region Combos

        void ddlIdioma_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                AsignarCodigoMA(txtCodigo, ddlTipoMaterial, ddlOrigen, ddlIdioma, lstAreasAcademicasAsignados, MaterialAcademicoOwner);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }

        }

        void ddlTipoMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                VisualizarMatarialProvisorio(chkMaterialProvisorio, ddlOrigen, ddlTipoMaterial, MaterialAcademicoOwner);
                AsignarCodigoMA(txtCodigo, ddlTipoMaterial, ddlOrigen, ddlIdioma, lstAreasAcademicasAsignados, MaterialAcademicoOwner);
                VisualizarRegistracion(tabRegistracion, MaterialAcademicoOwner, ddlTipoMaterial);
                VisualizarSolapaFoto(tabFoto, MaterialAcademicoOwner, ddlTipoMaterial, txtURL);
                IniSFoFoto();
                LlenarGrillaAutoria();
                if (ddlTipoMaterial.SelectedValue.Equals("0"))
                    chkExcluyeNovedad.Checked = false;
                else
                    chkExcluyeNovedad.Checked = (new TipoMaterialManager()).Get(int.Parse(ddlTipoMaterial.SelectedValue)).ExcluyeNovedad;
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void ddlOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                VisualizarAutorizacionUso(chkAutorizacionUsoProf, ddlOrigen);
                VisualizarConvenioComercializacion(chkTieneConvenio, ddlOrigen);
                VisualizarMatarialProvisorio(chkMaterialProvisorio, ddlOrigen, ddlTipoMaterial, MaterialAcademicoOwner);
                AsignarCodigoMA(txtCodigo, ddlTipoMaterial, ddlOrigen, ddlIdioma, lstAreasAcademicasAsignados, MaterialAcademicoOwner);
                MaterialAcademicoOwner.IdOrigen = (ddlOrigen.SelectedValue.Equals(ControlManager.ComboElementoExtra.Vacio.ToString())) ? 0 : int.Parse(ddlOrigen.SelectedValue);
                VisualizarRegistracion(tabRegistracion, MaterialAcademicoOwner, ddlTipoMaterial);
                LlenarGrillaAutoria();
                if (!(new OrigenManejador()).IsOrigenIAE(int.Parse(ddlOrigen.SelectedValue)))
                {
                    txtCodigo.Text = string.Empty;
                    txtCodigo.ReadOnly = false;
                }
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Botones

        void imbAgregarAA_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                AgregarAreaAcademica();
                AsignarCodigoMA(txtCodigo, ddlTipoMaterial, ddlOrigen, ddlIdioma, lstAreasAcademicasAsignados, MaterialAcademicoOwner);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbQuitarAA_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                QuitarAreaAcademica();
                AsignarCodigoMA(txtCodigo, ddlTipoMaterial, ddlOrigen, ddlIdioma, lstAreasAcademicasAsignados, MaterialAcademicoOwner);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbAgregarGA_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                AgregarGrupoAcademico();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbQuitarGA_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                QuitarGrupoAcademico();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbAgregarPC_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                AgregarPalabraClave();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbQuitarPC_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                QuitarPalabraClave();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void btnEditar_Click(object sender, EventArgs e) { }

        void btnCopiarFicha_Click(object sender, EventArgs e)
        {
            if (MaterialAcademicoOwner.Id == 0)
            {
                MostrarAlerta("Primero debe guardar el material actual.");
                return;
            }

            MaterialAcademicoOwner = (new MaterialAcademicoManager()).DuplicarMaterial(MaterialAcademicoOwner.Id, false, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name), HttpContext.Current.User.Identity.Name);
            Response.RedirectLocation = "MaterialesAcademicosEditar.aspx";
            Response.Redirect(string.Format("./MaterialesAcademicosEditar.aspx?{0}=1", EnumQueryStringPatameters.isMaterialDuplicado));
        }

        void btnGenerarVersion_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(new OrigenManejador()).IsOrigenIAE(MaterialAcademicoOwner.IdOrigen))
                    throw new Exception("No se puede versionar materiales con origen no IAE");

                int _va = MaterialAcademicoOwner.Version;

                MaterialAcademicoOwner = (new MaterialAcademicoManager()).DuplicarMaterial(MaterialAcademicoOwner.Id, true, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name), HttpContext.Current.User.Identity.Name);

                //BPM.Manager.Borrador(MaterialAcademicoOwner, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                Response.RedirectLocation = "MaterialesAcademicosEditar.aspx";
                Response.Redirect(string.Format("./MaterialesAcademicosEditar.aspx?{0}={1}&{2}={3}&{4}={5}", EnumQueryStringPatameters.id.ToString(), MaterialAcademicoOwner.Id.ToString(), EnumQueryStringPatameters.msgv.ToString(), _va.ToString(), EnumQueryStringPatameters.isMaterialVersionado.ToString(), "true"));
            }
            catch (Exception Ex)
            {
                MostrarAlerta(Ex.Message);
            }
            finally { }

        }

        void btnGrabar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString[EnumQueryStringPatameters.isMaterialVersionado.ToString()] == null)
                {
                    Grabar();
                    MostrarAlerta("Se guardó exitosamente el Material.");

                    MaterialAcademicoOwner = (new MaterialAcademicoManager()).Get(MaterialAcademicoOwner.Id);
                    IniSDoDocumentos();
                    Response.RedirectLocation = "MaterialesAcademicosEditar.aspx";
                    Response.Redirect(string.Format("./MaterialesAcademicosEditar.aspx?{0}={1}&{2}={3}", EnumQueryStringPatameters.id.ToString(), MaterialAcademicoOwner.Id, EnumQueryStringPatameters.isReload.ToString(), "1"));
                }
                else
                {
                    lblMessageConf.Text = "¿Desea generar la nueva versión del material.?";
                    ModalPopupMessageConBox.Show();
                }
            }
            catch (BusinessException ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", $@"Id de material academico: {MaterialAcademicoOwner.Id}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                if (ex.Data.Contains("UserMessage"))
                    MostrarAlerta(ex.Data["UserMessage"].ToString());
                else
                    MostrarAlerta("Error al generar el documento");
            }
            catch (TemplateException ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", $@"Id de material academico: {MaterialAcademicoOwner.Id}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta("El tipo de archivo adjunto no contiene el último formato del Templete Documentos Académicos. Por favor descargue nuevamente la plantilla actualizada.");
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", $@"Id de material academico: {MaterialAcademicoOwner.Id}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                if (ex.Data.Contains("UserMessage"))
                    MostrarAlerta(ex.Data["UserMessage"].ToString());
                else
                    MostrarAlerta("Error al generar el documento");
            }
        }

        void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                VolverAListado();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void btnGrabarVerificar_Click(object sender, EventArgs e)
        {
            try
            {
                MaterialAcademicoOwner.IdOrigen = int.Parse(ddlOrigen.SelectedValue);
                MaterialAcademicoOwner.Activo = chkActivo.Checked;
                MaterialAcademicoOwner.AutorizacionEmpresaProfesor = (ddlAutorizacionEmpresaProf.SelectedValue == null || ddlAutorizacionEmpresaProf.SelectedValue == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(ddlAutorizacionEmpresaProf.SelectedValue);
                Grabar();
                BPM.Manager.Verificar(MaterialAcademicoOwner, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                VolverAEdicionMaterialAcademico();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM,
                    Modulos.MaterialesAcademicos);
                MostrarAlerta(ex.Message);
            }
        }

        void btnGrabarRevisar_Click(object sender, EventArgs e)
        {
            try
            {
                MaterialAcademicoOwner.Activo = chkActivo.Checked;
                MaterialAcademicoOwner.IdOrigen = int.Parse(ddlOrigen.SelectedValue);
                rdpFechaRevisionActualizacion.SelectedDate = DateTime.Now;
                Grabar();
                BPM.Manager.Revisar(MaterialAcademicoOwner, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                VolverAEdicionMaterialAcademico();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM, Modulos.MaterialesAcademicos);
                MostrarAlerta(ex.Message);
            }
        }

        void btnGrabarPI_Click(object sender, EventArgs e)
        {
            try
            {
                MaterialAcademicoOwner.IdOrigen = int.Parse(ddlOrigen.SelectedValue);
                MaterialAcademicoOwner.Activo = chkActivo.Checked;
                MaterialAcademicoOwner.MaterialProvisorio = chkMaterialProvisorio.Checked;
                Grabar(true);
                BPM.Manager.Registrar(MaterialAcademicoOwner, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                VolverAEdicionMaterialAcademico();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM, Modulos.MaterialesAcademicos);
                MostrarAlerta(ex.Message);
            }
        }

        void btnGrabarPublicar_Click(object sender, EventArgs e)
        {
            try
            {
                MaterialAcademicoOwner.Activo = chkActivo.Checked;
                MaterialAcademicoOwner.IdOrigen = int.Parse(ddlOrigen.SelectedValue);
                MaterialAcademicoOwner.MaterialProvisorio = chkMaterialProvisorio.Checked;
                Grabar(true);
                BPM.Manager.Publicar_Interior(MaterialAcademicoOwner, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                VolverAEdicionMaterialAcademico();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM, Modulos.MaterialesAcademicos);
                MostrarAlerta(ex.Message);
            }
        }

        void btnGrabarPublicarExt_Click(object sender, EventArgs e)
        {
            try
            {
                MaterialAcademicoOwner.IdOrigen = int.Parse(ddlOrigen.SelectedValue);
                MaterialAcademicoOwner.Activo = chkActivo.Checked;
                MaterialAcademicoOwner.TieneConvenio = chkTieneConvenio.Checked;
                MaterialAcademicoOwner.AutorizacionEmpresaPI = ControlManager.ComboToBool(ddlAutorizacionEmpresaPI);
                MaterialAcademicoOwner.AutorizacionUsoPI = ControlManager.ComboToBool(ddlAutorizacionUsoPI);
                MaterialAcademicoOwner.ResguardoObra = ControlManager.ComboToBool(ddlResguardoObra);
                MaterialAcademicoOwner.ResguardoTitulo = ControlManager.ComboToBool(ddlResguardoTitulo);
                MaterialAcademicoOwner.ISBN = txtISBN.Text;
                MaterialAcademicoOwner.Comercializable = chkComercializable.Checked;

                if ((new OrigenManejador()).IsOrigenIAE(MaterialAcademicoOwner.IdOrigen))
                {
                    if (rdpFechaImpresionACES.SelectedDate == null)
                    {
                        throw new Exception("La fecha de impresion ACES no puede estar vacia.");
                    }
                    else
                        MaterialAcademicoOwner.FechaImpresionACES = rdpFechaImpresionACES.SelectedDate.Value;
                }

                Grabar();
                // Acá agrego pie de pagina
                if (MaterialAcademicoOwner.Documento != null)
                {
                    if (MaterialAcademicoOwner.RegeneraDoc)
                        WordTools.AddHeaderToFooters(MaterialAcademicoOwner.Id);
                    // Acá convierto de word a pdf y despues recargo la vizualiación de los documentos
                    WordTools.ConvertWordToPDF(MaterialAcademicoOwner.Id);
                }

                MaterialAcademicoOwner = (new MaterialAcademicoManager()).Get(MaterialAcademicoOwner.Id);
                IniSDoDocumentos();
                BPM.Manager.Publicar(MaterialAcademicoOwner, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                VolverAEdicionMaterialAcademico();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Procesos.BPM, Modulos.MaterialesAcademicos);
                MostrarAlerta(ex.Message);
            }
        }

        protected void btnRefrescar_Click(object sender, EventArgs e)
        {
            VolverAEdicionMaterialAcademico();
        }

        #endregion
        #region Checkboxes

        void chkMaterialProvisorio_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                validarBotonesEstados();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void chkAutorizacionUsoProf_CheckedChanged(object sender, EventArgs e)
        {
            validarBotonesEstados();
        }

        #endregion
        #region Fechas

        void rdpFechaEscritura_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            SetearFechaImpresionACES(rdpFechaEscritura, rdpFechaImpresionACES);
        }

        #endregion Fechas
        #endregion
        #region Solapas

        #region Datos Del Contenido del Material

        #region Combos

        void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Al cambiar la región, actualizo el combo de países
                LlenarComboPais(ControlManager.ComboValorExtra);
                LlenarComboCiudad(ControlManager.ComboValorExtra);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void ddlPais_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Al cambiar el paìs, actualizo el combo de ciudades
                LlenarComboCiudad(ControlManager.ComboValorExtra);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void ddlSector_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Al cambiar el sector, actualizo el combo de industrias
                LlenarComboIndustria(ControlManager.ComboValorExtra);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void ddlFuenteContexto_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetearAutorizacionEmpresa(ddlAutorizacionEmpresaProf, ddlAutorizacionEmpresaPI, ddlFuenteContexto);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion

        #endregion
        #region Delegados

        #region Botones

        void imbAsignarDelegado_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                if (AsignarDelegado())
                    LlenarGrillaDelegados();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Grillas

        void grdDelegados_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                HiddenField hf = grdDelegados.Rows[e.RowIndex].FindControl("hfIf") as HiddenField;
                if (hf != null)
                    QuitarDelegado(int.Parse(hf.Value.ToString()));
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void grdDelegados_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region Inicializacion Fila

                //Botón quitar delegado
                ImageButton imbEliminarDelegado = e.Row.FindControl("imbEliminarDelegado") as ImageButton;
                if (imbEliminarDelegado != null)
                    imbEliminarDelegado.OnClientClick = String.Format("return confirm('{0}')", WebConfigEntity.GetValueByKay(KEYs.MENSAJE_ELIMINAR_ELEMENTO));

                #endregion
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion

        #endregion
        #region Autoría

        #region Botones

        void imbAsignarAutor_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                AsignarAutor();
                LimpiarCamposAutoria();
                LlenarGrillaAutoria();
                LlenarGrillaContratosCesion();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
                //MostrarAlerta2(ex.Message);
            }
            finally
            { }
        }

        #endregion
        #region Grillas

        void grdAutoria_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region Inicializacion Fila

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //Botón quitar autor
                    ImageButton imbEliminarAutor = e.Row.FindControl("imbEliminarAutor") as ImageButton;
                    if (imbEliminarAutor != null)
                        //cuando hace click en eliminar, aparece un diálogo para confirmar
                        imbEliminarAutor.OnClientClick = String.Format("return confirm('{0}')", WebConfigEntity.GetValueByKay(KEYs.MENSAJE_ELIMINAR_ELEMENTO));

                    //Check cesión
                    CheckBox grdchkFirmaSecionProf = e.Row.FindControl("grdchkFirmaSecionProf") as CheckBox;
                    if (grdchkFirmaSecionProf != null)
                        //me guardo el índice de la fila en un atributo del checkbox
                        grdchkFirmaSecionProf.Attributes.Add("indice", e.Row.RowIndex.ToString());
                }

                #endregion
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }


        void grdAutoria_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                HiddenField hfIf = grdAutoria.Rows[indice].FindControl("hfIf") as HiddenField;
                bool refrescar = false;

                if (hfIf != null)
                {
                    switch (e.CommandName)
                    {
                        case "Eliminar":
                            if (QuitarAutor(Convert.ToInt32(hfIf.Value)))
                            {
                                LlenarGrillaAutoria();
                                LlenarGrillaContratosCesion();
                            }
                            break;
                        case "Subir":
                            refrescar = SubirAutor(Convert.ToInt32(hfIf.Value));
                            break;
                        case "Bajar":
                            refrescar = BajarAutor(Convert.ToInt32(hfIf.Value));
                            break;
                    }

                    if (refrescar)
                    {
                        var _a = from A in MaterialAcademicoOwner.Autorias
                                 orderby A.Orden ascending
                                 select A;
                        MaterialAcademicoOwner.Autorias = _a.ToList();
                        LlenarGrillaAutoria();
                        LlenarGrillaContratosCesion();
                    }
                }
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion

        #endregion
        #region Material Relacionado

        #region Botones

        /// <summary>
        /// Cuando cierra el modal pop-up se dispara el evento click del botón cargar materiales seleccionados
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void btnCargarMS_Click(object sender, EventArgs e)
        {
            try
            {
                AsignarMaterialesRelacionados();
                LlenarGrillaMaterialRelacionado();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Grillas

        void grdMaterialRelacionado_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                HiddenField hf = grdMaterialRelacionado.Rows[e.RowIndex].FindControl("hfIf") as HiddenField;
                if (hf != null && QuitarMaterialRelacionado(Convert.ToInt32(hf.Value)))
                    LlenarGrillaMaterialRelacionado();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion

        #endregion
        #region Observaciones

        void btnGenerarPiePagina_Click(object sender, EventArgs e)
        {
            try
            {
                object _docPersistente = MaterialAcademicoOwner.DocumentoPersistente;
                if (MaterialAcademicoOwner.Documento == null)
                {
                    MostrarAlerta("El material no contiene documento");
                    return;
                }

                Grabar();
                if (MaterialAcademicoOwner.RegeneraDoc)
                {
                    WordTools.AddHeaderToFooters(MaterialAcademicoOwner.Id);
                    MaterialAcademicoOwner = (new MaterialAcademicoManager()).Get(MaterialAcademicoOwner.Id);
                    MostrarAlerta("Generación exitosa");
                }
                MaterialAcademicoOwner.DocumentoPersistente = _docPersistente;
                IniSDoDocumentos();
            }
            catch (TemplateException ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", $@"Id de material academico: {MaterialAcademicoOwner.Id}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta("El tipo de archivo adjunto no contiene el último formato del Templete Documentos Académicos. Por favor descargue nuevamente la plantilla actualizada.");
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", $@"Id de material academico: {MaterialAcademicoOwner.Id}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion Observaciones
        #region Documentos
        #region Botones

        void btnAdjuntar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarIESE(MaterialAcademicoOwner);
                SetearDocumento(MaterialAcademicoOwner, fupAdjuntarDocumento);

                IniSDoDocumentos();
                btnGenerar.Visible = false;
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
                BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
            }
        }

        void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                if (MaterialAcademicoOwner.Id == 0)
                {
                    MostrarAlerta("Debe guardar el material antes de generar el pdf.");
                    return;
                }

                if (MaterialAcademicoOwner.Documento == null)
                {
                    MostrarAlerta("El material no contiene documento.");
                    return;
                }
                WordTools.ConvertWordToPDF(MaterialAcademicoOwner.Id);
                MaterialAcademicoOwner = (new MaterialAcademicoManager()).Get(MaterialAcademicoOwner.Id);

                IniSDoDocumentos();
                MostrarAlerta("El documento pdf se generó con éxito.");
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
                BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
            }
        }

        void imbIcono_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                MostrarDocumento();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbIconoPDF_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                MostrarDocumentoPDF();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
            }
        }






        #endregion
        #endregion
        #region Versionado

        void grdVersionado_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region Inicializacion Fila

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    MaterialAcademico miMaterial = (MaterialAcademico)e.Row.DataItem;
                    //Label ver versión
                    Label lblVersion = e.Row.FindControl("lblVersion") as Label;
                    if (lblVersion != null)
                        //cuando hace click en el label, muestra ese material
                        lblVersion.Attributes.Add("onclick", String.Format("window.open('MaterialesAcademicosEditar.aspx?id={0}&cerrar=1')", miMaterial.Id.ToString()));

                    //Campo Estado
                    Label lblVersionEstado = e.Row.FindControl("lblVersionEstado") as Label;
                    if (lblVersionEstado != null)
                        lblVersionEstado.Text = ((EnumEstadosDeProcesos.Estados)miMaterial.IdEstado.Value).ToString();

                    //Campo Habilitado
                    Label lblHabilitado = e.Row.FindControl("lblHabilitado") as Label;
                    if (lblHabilitado != null)
                    {
                        lblHabilitado.Text = "No";
                        if (miMaterial.Activo)
                            lblHabilitado.Text = "Sí";
                    }
                }


                #endregion
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Registración

        #region Grillas

        void grdContratosCesion_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region Inicializacion Fila

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //Check cesión
                    CheckBox grdchkFirmaSecionPI = e.Row.FindControl("grdchkFirmaSecionPI") as CheckBox;
                    if (grdchkFirmaSecionPI != null)
                        //me guardo el índice de la fila en un atributo del checkbox
                        grdchkFirmaSecionPI.Attributes.Add("indice", e.Row.RowIndex.ToString());
                }

                #endregion
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }


        #endregion Grillas
        #endregion Registración
        #region Foto

        void btnAdjuntarFoto_Click(object sender, EventArgs e)
        {
            try
            {
                SetearFoto(MaterialAcademicoOwner, fupAdjuntarFoto);
                IniSFoFoto();
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
                BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
            }
        }

        void lnkVerFoto_Click(object sender, EventArgs e)
        {
            try
            {
                MostrarFoto();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion

        #endregion

        #endregion
        #region Inicialización

        //Este metodo llama al método de inicialización de las propiedades, luego la cabecera y luego al de inicialización de solapas
        void Inicializacion()
        {
            #region Propiedades

            if (!IsPostBack)
            {
                //ID
                ID = 0;
                if (Request.QueryString[EnumQueryStringPatameters.isMaterialDuplicado.ToString()] == null && Request.QueryString[EnumQueryStringPatameters.isMaterialVersionado.ToString()] == null)
                {
                    if (Request.QueryString[EnumQueryStringPatameters.id.ToString()] != null && Request.QueryString[EnumQueryStringPatameters.id.ToString()] != string.Empty)
                        ID = Convert.ToInt32(Request.QueryString[EnumQueryStringPatameters.id.ToString()]);

                    //Entidad
                    //if (Request.QueryString[EnumQueryStringPatameters.isMaterialDuplicado.ToString()] == null)
                    MaterialAcademicoOwner = esNuevo ? new MaterialAcademico() : (new MaterialAcademicoManager()).Get(ID);

                }
                //Personas (todas)
                Personas = (new PersonaManager()).GetList();
                //Acción al salir
                cerrarAlSalir = (Request.QueryString[EnumQueryStringPatameters.cerrar.ToString()] != null && Request.QueryString[EnumQueryStringPatameters.cerrar.ToString()] == "1");
                //Lista de ids de materiales seleccionados
                IdMaterialesSeleccionados = new List<int>();

                //Cargo los controles para la validación de edicion
                ControlesEdicion = new List<object>();
                ControlesEdicion.Add(btnGenerar);
                ControlesEdicion.Add(btnGenerarPiePagina);
                ControlesEdicion.Add(btnGrabar);
                ControlesEdicion.Add(imbAsignarAutor);
                ControlesEdicion.Add(imbAgregarPersona);
                ControlesEdicion.Add(btnCancelar);
                ControlesEdicion.Add(imbAsignarDelegado);
                ControlesEdicion.Add(imbBuscarMaterialRelacionado);
                ControlesEdicion.Add(fupAdjuntarDocumento);
                ControlesEdicion.Add(btnAdjuntar);
                ControlesEdicion.Add(tabFoto);
            }

            #endregion
            #region Cabecera
            ActivarBotonRefrescar(btnRefrescar);
            IniCEventos();
            if (!IsPostBack)
            {
                IniCEtiquetas();
                IniCTextBoxes();
                IniCFechas();
                IniCCheckBoxes();
                IniCCombos();
                IniCListas();
                IniCValidaciones();
                if (ddlTipoMaterial.SelectedValue.EndsWith("0"))
                    chkExcluyeNovedad.Checked = false;
                else
                    chkExcluyeNovedad.Checked = (new TipoMaterialManager()).Get(int.Parse(ddlTipoMaterial.SelectedValue)).ExcluyeNovedad;
            }

            #endregion
            #region Solapas
            #region Contenido del Material

            IniSCMEventos();
            if (!IsPostBack)
            {
                IniSCMCombos();
                IniSCMTextBoxes();
            }

            #endregion
            #region Delegados

            IniSDEventos();
            IniSDTextBoxes();
            if (!IsPostBack)
            {
                IniSDFechas();
                IniSDGrillas();
            }

            #endregion
            #region Autoría

            IniSAEventos();
            IniSATextBoxes();
            if (!IsPostBack)
            {
                IniSACombos();
                IniSAGrillas();
            }

            #endregion
            #region Material Relacionado

            IniSMREventos();
            if (!IsPostBack)
            {
                IniSMRGrillas();
            }

            #endregion
            #region Observaciones

            IniSOEventos();
            if (!IsPostBack)
            {
                IniSOTextBoxes();
                IniSOCheckBoxes();
            }

            #endregion
            #region Documentos

            IniSDoEventos();
            if (!IsPostBack)
            {
                IniSDoDocumentos();
            }

            #endregion
            #region Versionado

            IniSVEventos();
            if (!IsPostBack)
            {
                IniSVGrillas();
            }

            #endregion
            #region Registración

            IniSREventos();
            if (!IsPostBack)
            {
                IniSRCombos();
                IniSRTextBoxes();
                IniSRGrillas();
            }

            #endregion
            #region Foto

            IniSFoEventos();
            if (!IsPostBack)
            {
                IniSFoFoto();
                IniSFoTextBoxes();
            }
            VisualizarSolapaFoto(tabFoto, MaterialAcademicoOwner, ddlTipoMaterial, txtURL);


            #endregion
            #endregion
        }

        #region Cabecera

        /// <summary>
        /// Se asignan los métodos de los eventos a los controles de la cabecera del formulario
        /// </summary>
        void IniCEventos()
        {
            #region Botones

            //Botones agregar y quitar de areas academicas
            imbAgregarAA.Click += new ImageClickEventHandler(imbAgregarAA_Click);
            imbQuitarAA.Click += new ImageClickEventHandler(imbQuitarAA_Click);
            //Botones agregar y quitar de grupos academicos
            imbAgregarGA.Click += new ImageClickEventHandler(imbAgregarGA_Click);
            imbQuitarGA.Click += new ImageClickEventHandler(imbQuitarGA_Click);
            //Botones agregar y quitar de palabras clave
            imbAgregarPC.Click += new ImageClickEventHandler(imbAgregarPC_Click);
            imbQuitarPC.Click += new ImageClickEventHandler(imbQuitarPC_Click);

            //Botonera de abajo
            //btnEditar.Click += new EventHandler(btnEditar_Click);
            btnCopiarFicha.Click += new EventHandler(btnCopiarFicha_Click);
            //btnCopiarFicha.OnClientClick = String.Format("if(window.confirm('{0}'){alert('hola');}", WebConfigEntity.GetValueByKay(KEYs.MENSAJE_AGREGAR_MAT_RELACIONADO));
            btnGenerarVersion.Click += new EventHandler(btnGenerarVersion_Click);
            btnGrabar.Click += new EventHandler(btnGrabar_Click);
            btnCancelar.Click += new EventHandler(btnCancelar_Click);
            if (cerrarAlSalir)
                btnCancelar.OnClientClick = "window.close();";
            btnGrabarVerificar.Click += new EventHandler(btnGrabarVerificar_Click);
            btnGrabarRevisar.Click += new EventHandler(btnGrabarRevisar_Click);
            btnGrabarPI.Click += new EventHandler(btnGrabarPI_Click);
            btnGrabarPublicar.Click += new EventHandler(btnGrabarPublicar_Click);
            btnGrabarPublicarExt.Click += new EventHandler(btnGrabarPublicarExt_Click);

            #endregion
            #region Combos

            ddlOrigen.SelectedIndexChanged += new EventHandler(ddlOrigen_SelectedIndexChanged);
            ddlTipoMaterial.SelectedIndexChanged += new EventHandler(ddlTipoMaterial_SelectedIndexChanged);
            ddlIdioma.SelectedIndexChanged += new EventHandler(ddlIdioma_SelectedIndexChanged);

            #endregion
            #region CheckBoxes

            chkMaterialProvisorio.CheckedChanged += new EventHandler(chkMaterialProvisorio_CheckedChanged);

            #endregion
            #region Fechas

            rdpFechaEscritura.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(rdpFechaEscritura_SelectedDateChanged);

            #endregion Fechas
        }

        /// <summary>
        /// Se inicializan las etiquetas de la cabecera del formulario
        /// </summary>
        void IniCEtiquetas()
        {
            //Poner como propieda default del objeto (capa de negocio) el estado default borrador
            lblEstado.Text = string.Format("Estado: {0}", ((EnumEstadosDeProcesos.Estados)MaterialAcademicoOwner.IdEstado).ToString().Replace("_", " "));
        }

        /// <summary>
        /// Se inicializan las cajas de texto de la cabecera del formulario
        /// </summary>
        void IniCTextBoxes()
        {
            txtISBN.Text = MaterialAcademicoOwner.ISBN;
            txtCodigo.Text = MaterialAcademicoOwner.Codigo;
            txtVersion.Text = MaterialAcademicoOwner.Version.ToString();
            txtTitulo.Text = MaterialAcademicoOwner.Titulo;
            txtAlfabetizacion.Text = MaterialAcademicoOwner.Alfabetizacion.ToString();
            txtAbstract.Text = MaterialAcademicoOwner.Abstract;
        }

        /// <summary>
        /// Se inicializan los campos de fecha de la cabecera del formulario
        /// </summary>
        void IniCFechas()
        {
            rdpFechaImpresionACES.SelectedDate = MaterialAcademicoOwner.FechaImpresionACES;
            rdpFechaCatalogacionCopyright.SelectedDate = MaterialAcademicoOwner.FechaCatalogacionCopyright;
            rdpFechaEscritura.SelectedDate = MaterialAcademicoOwner.FechaEscritura;
            rdpFechaRevisionActualizacion.SelectedDate = MaterialAcademicoOwner.FechaRevisionActualizacion;
        }

        /// <summary>
        /// Se inicializan los checkboxes de la cabecera del formulario
        /// </summary>
        void IniCCheckBoxes()
        {
            chkMaterialProvisorio.Checked = MaterialAcademicoOwner.MaterialProvisorio;
            if (MaterialAcademicoOwner.AutorizacionUsoProf != null)
                chkAutorizacionUsoProf.Checked = (bool)MaterialAcademicoOwner.AutorizacionUsoProf;
            if (MaterialAcademicoOwner.TieneConvenio != null)
                chkTieneConvenio.Checked = (bool)MaterialAcademicoOwner.TieneConvenio;
            if (MaterialAcademicoOwner.IsNovedad != null)
                chkNovedad.Checked = (bool)MaterialAcademicoOwner.IsNovedad;
            if (MaterialAcademicoOwner.IsDestacado != null)
                chkDestacado.Checked = (bool)MaterialAcademicoOwner.IsDestacado;
            if (MaterialAcademicoOwner.Comercializable != null)
                chkComercializable.Checked = (bool)MaterialAcademicoOwner.Comercializable;

            ActivarControlByRol(chkActivo);
            if (esNuevo)
            {
                chkActivo.Checked = true;
                chkActivo.Enabled = false;
            }
            else
            {
                chkActivo.Checked = MaterialAcademicoOwner.Activo;
                chkActivo.Enabled = MaterialAcademicoOwner.Activo;
            }
        }

        /// <summary>
        /// Se inicializan los combos de la cabecera del formulario
        /// </summary>
        void IniCCombos()
        {
            LlenarComboTipoMaterial(MaterialAcademicoOwner.IdTipoMaterial.ToString());
            LlenarComboOrigen(MaterialAcademicoOwner.IdOrigen.ToString());
            LlenarComboIdioma(MaterialAcademicoOwner.IdIdioma.ToString());
            LlenarComboTipoTituloAplicacion(MaterialAcademicoOwner.IdTipoTituloAplicacion.ToString());
            LlenarComboDear();
        }

        void LlenarComboDear()
        {
            if (!IsPostBack)
            {
                cboDear.DataSource = (new DearManager()).GetList();
                cboDear.DataValueField = "Id";
                cboDear.DataTextField = "DescripcionEspanol";
                cboDear.DataBind();
                cboDear.Items.Add((new ListItem(string.Empty, "0")));
                cboDear.SelectedValue = "0";
            }
        }

        /// <summary>
        /// Se inicializan las listas de la cabecera del formulario
        /// </summary>
        void IniCListas()
        {
            //Cargo las areas Academicas disponibles
            LlenarListaAreasSeleccion();
            //Cargo las areas Academicas asignadas
            LlenarListaAreasAsignadas();
            //Cargo los grupos academicos disponibles
            LlenarListaGruposSeleccion();
            //Cargo los grupos academicos asignados
            LlenarListaGruposAsignados();
            //Cargo las palabras claves disponibles
            LlenarListaPalabrasSeleccion();
            //Cargo las palabras claves asignadas
            LlenarListaPalabrasAsignadas();
            //Cargo la lista de autores
            LlenarListaAutores();
        }

        /// <summary>
        /// Se inicializan las validaciones de la cabecera del formulario
        /// </summary>
        void IniCValidaciones()
        {
            VisualizarAutorizacionUso(chkAutorizacionUsoProf, ddlOrigen);
            VisualizarConvenioComercializacion(chkTieneConvenio, ddlOrigen);
            VisualizarMatarialProvisorio(chkMaterialProvisorio, ddlOrigen, ddlTipoMaterial, MaterialAcademicoOwner);
        }

        #endregion
        #region Solapas

        #region Datos del contenido del Material

        /// <summary>
        /// Se inicializan los eventos de los elementos de la solapa de contenido de material
        /// </summary>
        void IniSCMEventos()
        {
            #region Combos

            ddlRegion.SelectedIndexChanged += new EventHandler(ddlRegion_SelectedIndexChanged);
            ddlPais.SelectedIndexChanged += new EventHandler(ddlPais_SelectedIndexChanged);
            ddlSector.SelectedIndexChanged += new EventHandler(ddlSector_SelectedIndexChanged);
            ddlFuenteContexto.SelectedIndexChanged += new EventHandler(ddlFuenteContexto_SelectedIndexChanged);

            #endregion
        }

        /// <summary>
        /// Se inicializan los textboxes de la solapa de contenido de material
        /// </summary>
        void IniSCMTextBoxes()
        {
            txtNroPaginas.Text = MaterialAcademicoOwner.NroPaginas.ToString();
            txtEmpresaProtagonista.Text = MaterialAcademicoOwner.EmpresaProtagonista;
            txtPaginaDesde.Text = MaterialAcademicoOwner.PaginaDesde.ToString();
            txtPaginaHasta.Text = MaterialAcademicoOwner.PaginaHasta.ToString();
        }

        /// <summary>
        /// Se inicializan los combos de la solapa de contenido de material
        /// </summary>
        void IniSCMCombos()
        {
            LlenarComboRegion(MaterialAcademicoOwner.IdRegion.ToString());
            LlenarComboPais(MaterialAcademicoOwner.IdPais.ToString());
            LlenarComboCiudad(MaterialAcademicoOwner.IdCiudad.ToString());
            if (!esNuevo)
            {
                LlenarComboSector(MaterialAcademicoOwner.IdIndustria != null ? (new IndustriaManager()).Get((int)MaterialAcademicoOwner.IdIndustria).IdSectorEspecifico.ToString() : ControlManager.ComboValorExtra);
                LlenarComboIndustria(MaterialAcademicoOwner.IdIndustria.ToString());
            }
            else
            {
                LlenarComboSector(ControlManager.ComboValorExtra);
                LlenarComboIndustria(ControlManager.ComboValorExtra);
            }

            LlenarComboFacturacionAnual(MaterialAcademicoOwner.IdFacturacionAnual.ToString());
            LlenarComboCantEmpleados(MaterialAcademicoOwner.IdCantidadEmpleados.ToString());
            LlenarComboFuente(MaterialAcademicoOwner.IdFuenteContexto.ToString());
            LlenarComboAutorizacionEmpresaProfesor(MaterialAcademicoOwner.AutorizacionEmpresaProfesor != null ? MaterialAcademicoOwner.AutorizacionEmpresaProfesor.ToString() : ControlManager.ComboValorExtra);
        }

        #endregion
        #region Delegados

        /// <summary>
        /// Se inicializan los eventos de los elementos de la solapa de Delegados
        /// </summary>
        void IniSDEventos()
        {
            #region Botones

            imbAsignarDelegado.Click += new ImageClickEventHandler(imbAsignarDelegado_Click);

            #endregion
            #region Grillas

            grdDelegados.RowDataBound += new GridViewRowEventHandler(grdDelegados_RowDataBound);
            grdDelegados.RowDeleting += new GridViewDeleteEventHandler(grdDelegados_RowDeleting);

            #endregion
        }

        /// <summary>
        /// Se inicializan los textboxes de la solapa de Delegados
        /// </summary>
        void IniSDTextBoxes()
        {
            LlenarTextboxDelegado();
            if (!IsPostBack)
            {
                LlenarTextboxCreador();
            }
        }

        /// <summary>
        /// Se inicializan las fechas de la solapa de Delegados
        /// </summary>
        void IniSDFechas()
        {
            rdpFechaOcurrencia.SelectedDate = MaterialAcademicoOwner.FechaOcurrencia;
        }

        /// <summary>
        /// Se inicializan las grillas de la solapa de Delegados
        /// </summary>
        void IniSDGrillas()
        {
            LlenarGrillaDelegados();
        }

        #endregion
        #region Autoría

        /// <summary>
        /// Se inicializan los eventos de los elementos de la solapa de Autoria
        /// </summary>
        void IniSAEventos()
        {

            #region Botones

            imbAsignarAutor.Click += new ImageClickEventHandler(imbAsignarAutor_Click);

            #endregion
            #region Grillas

            grdAutoria.RowDataBound += new GridViewRowEventHandler(grdAutoria_RowDataBound);
            grdAutoria.RowCommand += new GridViewCommandEventHandler(grdAutoria_RowCommand);

            #endregion
        }

        /// <summary>
        /// Se inicializan los combos de la solapa de Autoria
        /// </summary>
        void IniSACombos()
        {
            LlenarComboMencion();
        }

        /// <summary>
        /// Se inicializan los textboxes de la solapa de Autoria
        /// </summary>
        void IniSATextBoxes()
        {
            LlenarTextboxAutor();
        }

        /// <summary>
        /// Se inicializan las grillas de la solapa de Autoria
        /// </summary>
        void IniSAGrillas()
        {
            LlenarGrillaAutoria();
        }

        #endregion
        #region Material Relacionado

        /// <summary>
        /// Se inicializan los eventos de los elementos de la solapa de Material Relacionado
        /// </summary>
        void IniSMREventos()
        {
            #region Botones

            btnCargarMS.Click += new EventHandler(btnCargarMS_Click);

            #endregion
            #region Grillas

            grdMaterialRelacionado.RowDeleting += new GridViewDeleteEventHandler(grdMaterialRelacionado_RowDeleting);

            #endregion
        }

        /// <summary>
        /// Se inicializan las grillas de la solapa de Material Relacionado
        /// </summary>
        void IniSMRGrillas()
        {
            LlenarGrillaMaterialRelacionado();
        }

        #endregion
        #region Observaciones

        /// <summary>
        /// Se inicializan los eventos de los elementos de la solapa de Observaciones
        /// </summary>
        void IniSOEventos()
        {
            #region Botones

            btnGenerarPiePagina.Click += new EventHandler(btnGenerarPiePagina_Click);

            #endregion
        }

        /// <summary>
        /// Se inicializan los textboxes de la solapa de Observaciones
        /// </summary>
        void IniSOTextBoxes()
        {
            txtObservaciones.Text = MaterialAcademicoOwner.Observaciones;
        }

        /// <summary>
        /// Se inicializan los checkboxes de la solapa de Observaciones
        /// </summary>
        void IniSOCheckBoxes()
        {
            if (esNuevo)
                chkRegeneraDoc.Checked = true;
            else
                chkRegeneraDoc.Checked = MaterialAcademicoOwner.RegeneraDoc;
        }

        #endregion
        #region Documentos

        /// <summary>
        /// Se inicializan los eventos de la solapa de Documentos
        /// </summary>
        void IniSDoEventos()
        {
            btnAdjuntar.Click += new EventHandler(btnAdjuntar_Click);
            btnGenerar.Click += new EventHandler(btnGenerar_Click);
            imbIcono.Click += new ImageClickEventHandler(imbIcono_Click);
            imbIconoPDF.Click += new ImageClickEventHandler(imbIconoPDF_Click);
        }

        /// <summary>
        /// Inicializa los campos necesarios para cargar y descargar documentos
        /// </summary>
        void IniSDoDocumentos()
        {
            if (MaterialAcademicoOwner.Documento != null)
            {
                imbIcono.ImageUrl = "~/Imagenes/" + MaterialAcademicoValidationLogic.TipoContenidoImagen(MaterialAcademicoOwner.DocumentoExtension);
                imbIcono.Visible = true;
                lblDocumentoNombre.Text = MaterialAcademicoOwner.DocumentoNombre;
                lblDocumentoNombre.Visible = true;

                //Botón Adjuntar
                btnAdjuntar.OnClientClick = String.Format("return confirm('{0}')", WebConfigEntity.GetValueByKay(KEYs.MENSAJE_ADJUNTAR_DOCUMENTO));
            }

            //valido si se modifico el documento
            if (ValidarUploadDocumento(MaterialAcademicoOwner))
            {
                pnlDocumentoDOCWaring.Height = 0;
                pnlDocumentoPDFWaring.Height = 0;
            }
            else
            {
                if (!MaterialAcademicoOwner.RegeneraDoc && (new MaterialAcademicoManager()).IsDocumentoWord(MaterialAcademicoOwner))
                    pnlDocumentoDOCWaring.Height = 20;

                pnlDocumentoPDFWaring.Height = 20;
            }

            if ((new MaterialAcademicoManager()).IsDocumentoWord(MaterialAcademicoOwner))
                btnGenerar.Visible = true;
            else
                btnGenerar.Visible = false;



            SecurityManager SM = new SecurityManager();




            if (MaterialAcademicoOwner.DocumentoPDF != null)
            {



                if ((new MaterialAcademicoManager()).IsDocumentoWord(MaterialAcademicoOwner))
                {
                    imbIconoPDF.ImageUrl = "~/Imagenes/icon_pdf.gif";
                    lblDocumentoNombrePDF.Text = MaterialAcademicoOwner.DocumentoNombre.Replace(".doc", ".pdf").Replace(".pdfx", ".pdf");
                }
                else
                {
                    imbIconoPDF.ImageUrl = "~/Imagenes/" + MaterialAcademicoValidationLogic.TipoContenidoImagen(MaterialAcademicoOwner.DocumentoExtension);
                    lblDocumentoNombrePDF.Text = MaterialAcademicoOwner.DocumentoNombre;
                }

                imbIconoPDF.Visible = true;
                lblDocumentoNombrePDF.Visible = true;

            }

        }


        #endregion
        #region Versionado

        /// <summary>
        /// Se inicializan los eventos de los elementos de la solapa de Versionado
        /// </summary>
        void IniSVEventos()
        {
            #region Grillas

            grdVersionado.RowDataBound += new GridViewRowEventHandler(grdVersionado_RowDataBound);

            #endregion
        }

        /// <summary>
        /// Se inicializan las grillas de la solapa de Versionado
        /// </summary>
        void IniSVGrillas()
        {
            LlenarGrillaVersionado();
        }


        #endregion
        #region Registración

        /// <summary>
        /// Se inicializan los eventos de los elementos de la solapa de Registración
        /// </summary>
        void IniSREventos()
        {
            grdContratosCesion.RowDataBound += new GridViewRowEventHandler(grdContratosCesion_RowDataBound);
        }

        /// <summary>
        /// Se inicializan los textboxes de la solapa de Registración
        /// </summary>
        void IniSRTextBoxes()
        {
            if (MaterialAcademicoOwner.Catalogacion != null)
                txtCatalogacion.Text = MaterialAcademicoOwner.Catalogacion.ToString();
        }

        /// <summary>
        /// Se inicializan los combos de la solapa de Registración
        /// </summary>
        void IniSRCombos()
        {
            LlenarComboAutorizacionEmpresaPI(MaterialAcademicoOwner.AutorizacionEmpresaPI != null ? MaterialAcademicoOwner.AutorizacionEmpresaPI.ToString() : ControlManager.ComboValorExtra);
            LlenarComboAutorizacionUsoPI(MaterialAcademicoOwner.AutorizacionUsoPI != null ? MaterialAcademicoOwner.AutorizacionUsoPI.ToString() : ControlManager.ComboValorExtra);
            LlenarComboResguardoTitulo(MaterialAcademicoOwner.ResguardoTitulo != null ? MaterialAcademicoOwner.ResguardoTitulo.ToString() : ControlManager.ComboValorExtra);
            LlenarComboResguardoObra(MaterialAcademicoOwner.ResguardoObra != null ? MaterialAcademicoOwner.ResguardoObra.ToString() : ControlManager.ComboValorExtra);
        }

        /// <summary>
        /// Se inicializan las grillas de la solapa de Registración
        /// </summary>
        void IniSRGrillas()
        {
            LlenarGrillaContratosCesion();
        }


        #endregion
        #region Foto

        /// <summary>
        /// Se inicializan los eventos de la solapa de la Foto
        /// </summary>
        void IniSFoEventos()
        {
            btnAdjuntarFoto.Click += new EventHandler(btnAdjuntarFoto_Click);
            lnkVerFoto.Click += new EventHandler(lnkVerFoto_Click);
        }

        /// <summary>
        /// 
        /// </summary>
        void IniSFoFoto()
        {
            if (MaterialAcademicoOwner.Foto != null)
            {
                lnkVerFoto.Visible = true;
            }
            else
            {
                lnkVerFoto.Visible = false;
            }
        }

        void IniSFoTextBoxes()
        {
            txtURL.Text = MaterialAcademicoOwner.URL;
        }

        #endregion

        #endregion

        #endregion
        #region Seguridad

        /// <summary>
        /// Este método establece la seguridad de los controles del formulario
        /// </summary>
        void EstablecerSeguridad()
        {
            //Se establece permiso o denegación para la función de alta
            PermitirAlta();
            //Se establece permiso o denegación para la función de edición
            //ValidarEdicion(btnEditar, MaterialAcademicoOwner);
            //Se establece permiso o denegación para los botones de estados
            validarBotonesEstados();
            //Se establece permiso o denegación para el objeto de Observaciones
            ActivarControlByRol(tabObservaciones);
            ActivarControlByRol(TabVersionado);
            ActivarControlByRol(chkComercializable);
            ActivarControlByRol(ddlOrigen);
        }

        void ValidarControlesPorCodigo()
        {
            bool _habilitar = (MaterialAcademicoOwner.Id == 0);

            if (Request.QueryString[EnumQueryStringPatameters.isMaterialVersionado.ToString()] != null)
                _habilitar = false;

            ddlOrigen.Enabled = (ddlOrigen.Enabled && _habilitar);
            ddlTipoMaterial.Enabled = _habilitar;
            ddlIdioma.Enabled = _habilitar;
            imbAgregarAA.Visible = _habilitar;
            imbQuitarAA.Visible = _habilitar;

        }

        #endregion
        #region Componentes Web
        #region Cabecera
        #region Combos

        void LlenarComboTipoMaterial(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlTipoMaterial, (new TipoMaterialManager()).GetList(), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboOrigen(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlOrigen, (new OrigenManejador()).GetList(), "Id", "Descripcion", valorInicial);

        }

        void LlenarComboIdioma(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlIdioma, (new IdiomaManager()).GetList(), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboTipoTituloAplicacion(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlTipoTituloAplicacion, (new TipoTituloAplicacionManager()).GetList(), "Id", "Descripcion", valorInicial);
        }

        #endregion
        #region Botones

        void validarBotonesEstados()
        {
            ValidarBotoneCambioEstado(btnGrabarVerificar, EnumEstadosDeProcesos.Estados.Verificar, MaterialAcademicoOwner);
            ValidarBotoneCambioEstado(btnGrabarRevisar, EnumEstadosDeProcesos.Estados.Revisar, MaterialAcademicoOwner);
            ValidarBotoneCambioEstado(btnGrabarPublicar, EnumEstadosDeProcesos.Estados.Publicado_Interior, MaterialAcademicoOwner);
            ValidarBotoneCambioEstado(btnGrabarPublicarExt, EnumEstadosDeProcesos.Estados.Publicado, MaterialAcademicoOwner);
            ValidarBotoneCambioEstado(btnGrabarPI, EnumEstadosDeProcesos.Estados.Registrar, MaterialAcademicoOwner);
            VisualizarCopiarFicha_GenerarVersion(btnCopiarFicha, btnGenerarVersion, MaterialAcademicoOwner);
            MaterialAcademicoOwner.IdOrigen = int.Parse(ddlOrigen.SelectedValue);
            MaterialAcademicoOwner.AutorizacionUsoProf = chkAutorizacionUsoProf.Checked;
            VisualizarBotonesByOwner(imbAsignarDelegado, MaterialAcademicoOwner);
            ActivarControlByRol(panDoc);
            VisualizarDocumentoOperativo(pnlWord, btnGenerar, MaterialAcademicoOwner);
            if (panDoc.Visible)
                VisualizarDocumento(panDoc, MaterialAcademicoOwner);
        }

        void ActivarBotonRefrescar(object buttonCtrl)
        {
            Button btn = ((Button)buttonCtrl);
            btn.Visible = MaterialAcademicoOwner.Id != 0;
        }

        #endregion
        #region Listas
        #region Areas Academicas

        void AgregarAreaAcademica()
        {
            // Para cada item seleccionado de la lista de areas disponibles
            int[] selectedItems;
            selectedItems = lstAreasAcademicasSeleccion.GetSelectedIndices();
            if (selectedItems.Count() > 0)
            {
                for (int i = 0; i < selectedItems.Count(); i++)
                    // Agrego el item seleccionado a la lista de areas asignadas de la entidad MaterialAcademicoOwner
                    MaterialAcademicoOwner.AreasAcademicas.Add((new AreaAcademicaManejador()).Get(int.Parse(lstAreasAcademicasSeleccion.Items[selectedItems[i]].Value)));
                // Recargo el componente web de lista de areas academicas seleccionadas con el atributo areasAcademicas de la entidad MaterialAcademicoOwner
                LlenarListaAreasAsignadas();
                // Recargo el componente web de lista de areas academicas disponibles con el atributo areasAcademicas de la entidad MaterialAcademicoOwner
                LlenarListaAreasSeleccion();
            }
        }

        void QuitarAreaAcademica()
        {
            // Para cada item seleccionado de la lista de areas asignadas
            int[] selectedItems;
            selectedItems = lstAreasAcademicasAsignados.GetSelectedIndices();
            if (selectedItems.Count() > 0)
            {
                for (int i = 0; i < selectedItems.Count(); i++)
                {
                    var _result = from AA in MaterialAcademicoOwner.AreasAcademicas
                                  where AA.Id == int.Parse(lstAreasAcademicasAsignados.Items[selectedItems[i]].Value)
                                  select AA;
                    if (_result.Count() > 0)
                        // Quito el item seleccionado de la lista de areas de la entidad MaterialAcademicoOwner
                        MaterialAcademicoOwner.AreasAcademicas.Remove(_result.ElementAt(0));
                }
                // Recargo el componente web de lista de areas academicas seleccionadas con el atributo areasAcademicas de la entidad MaterialAcademicoOwner
                LlenarListaAreasAsignadas();
                // Recargo el componente web de lista de areas academicas disponibles con el atributo areasAcademicas de la entidad MaterialAcademicoOwner
                LlenarListaAreasSeleccion();
            }
        }

        void LlenarListaAreasAsignadas()
        {
            ControlManager.LlenarLista(lstAreasAcademicasAsignados, MaterialAcademicoOwner.AreasAcademicas, "Id", "DescripcionInterna");
        }

        void LlenarListaAreasSeleccion()
        {
            ControlManager.LlenarLista(lstAreasAcademicasSeleccion, (new MaterialAcademicoManager()).GetAreaAcademicoNoAsignadas(MaterialAcademicoOwner.AreasAcademicas), "Id", "DescripcionInterna");
        }

        #endregion
        #region Grupos académicos


        void AgregarGrupoAcademico()
        {
            // Para cada item seleccionado de la lista de grupos disponibles
            int[] selectedItems;
            selectedItems = lstGruposAcademicosSeleccion.GetSelectedIndices();
            if (selectedItems.Count() > 0)
            {
                for (int i = 0; i < selectedItems.Count(); i++)
                    // Agrego el item seleccionado a la lista de grupos asignados de la entidad MaterialAcademicoOwner
                    MaterialAcademicoOwner.GruposAcademicos.Add((new GrupoAcademicoManager()).Get(int.Parse(lstGruposAcademicosSeleccion.Items[selectedItems[i]].Value)));
                // Recargo el componente web de lista de grupos académicos seleccionados con el atributo gruposAcademicos de la entidad MaterialAcademicoOwner
                LlenarListaGruposAsignados();
                // Recargo el componente web de lista de grupos académicos disponibles con el atributo GruposAcademicos de la entidad MaterialAcademicoOwner
                LlenarListaGruposSeleccion();
            }
        }

        void QuitarGrupoAcademico()
        {
            // Para cada item seleccionado de la lista de grupos asignados
            int[] selectedItems;
            selectedItems = lstGruposAcademicosAsignados.GetSelectedIndices();
            if (selectedItems.Count() > 0)
            {
                for (int i = 0; i < selectedItems.Count(); i++)
                {
                    var _result = from AA in MaterialAcademicoOwner.GruposAcademicos
                                  where AA.Id == int.Parse(lstGruposAcademicosAsignados.Items[selectedItems[i]].Value)
                                  select AA;
                    if (_result.Count() > 0)
                        // Quito el item seleccionado de la lista de grupos academicos de la entidad MaterialAcademicoOwner
                        MaterialAcademicoOwner.GruposAcademicos.Remove(_result.ElementAt(0));
                }
                // Recargo el componente web de lista de grupos académicos seleccionados con el atributo gruposAcademicos de la entidad MaterialAcademicoOwner
                LlenarListaGruposAsignados();
                // Recargo el componente web de lista de grupos académicos disponibles con el atributo GruposAcademicos de la entidad MaterialAcademicoOwner
                LlenarListaGruposSeleccion();
            }
        }

        void LlenarListaGruposAsignados()
        {
            ControlManager.LlenarLista(lstGruposAcademicosAsignados, MaterialAcademicoOwner.GruposAcademicos, "Id", "Descripcion");
        }

        void LlenarListaGruposSeleccion()
        {
            ControlManager.LlenarLista(lstGruposAcademicosSeleccion, (new MaterialAcademicoManager()).GetGruposAcademicosNoAsignados(MaterialAcademicoOwner.GruposAcademicos), "Id", "Descripcion");
        }


        #endregion
        #region Palabras claves


        void AgregarPalabraClave()
        {
            // Para cada item seleccionado de la lista de palabras claves disponibles
            int[] selectedItems;
            selectedItems = lstPalabrasClaveSeleccion.GetSelectedIndices();
            if (selectedItems.Count() > 0)
            {
                for (int i = 0; i < selectedItems.Count(); i++)
                    // Agrego el item seleccionado a la lista de palabras claves asignadas de la entidad MaterialAcademicoOwner
                    MaterialAcademicoOwner.PalabrasClaves.Add((new PalabraClaveManager()).Get(int.Parse(lstPalabrasClaveSeleccion.Items[selectedItems[i]].Value)));
                // Recargo el componente web de lista de palabras claves seleccionadas con el atributo PalabrasClaves de la entidad MaterialAcademicoOwner
                LlenarListaPalabrasAsignadas();
                // Recargo el componente web de lista de palabras claves disponibles con el atributo PalabrasClaves de la entidad MaterialAcademicoOwner
                LlenarListaPalabrasSeleccion();
            }
        }

        void QuitarPalabraClave()
        {
            // Para cada item seleccionado de la lista de palabras claves asignadas
            int[] selectedItems;
            selectedItems = lstPalabrasClaveAsignadas.GetSelectedIndices();
            if (selectedItems.Count() > 0)
            {
                for (int i = 0; i < selectedItems.Count(); i++)
                {
                    var _result = from AA in MaterialAcademicoOwner.PalabrasClaves
                                  where AA.Id == int.Parse(lstPalabrasClaveAsignadas.Items[selectedItems[i]].Value)
                                  select AA;
                    if (_result.Count() > 0)
                        // Quito el item seleccionado de la lista de grupos academicos de la entidad MaterialAcademicoOwner
                        MaterialAcademicoOwner.PalabrasClaves.Remove(_result.ElementAt(0));
                }
                // Recargo el componente web de lista de palabras claves seleccionadas con el atributo PalabrasClaves de la entidad MaterialAcademicoOwner
                LlenarListaPalabrasAsignadas();
                // Recargo el componente web de lista de palabras claves disponibles con el atributo PalabrasClaves de la entidad MaterialAcademicoOwner
                LlenarListaPalabrasSeleccion();
            }
        }

        void LlenarListaPalabrasAsignadas()
        {
            ControlManager.LlenarLista(lstPalabrasClaveAsignadas, MaterialAcademicoOwner.PalabrasClaves, "Id", "Descripcion");
        }

        void LlenarListaPalabrasSeleccion()
        {
            ControlManager.LlenarLista(lstPalabrasClaveSeleccion, (new MaterialAcademicoManager()).GetPalabraClaveNoAsignadas(MaterialAcademicoOwner.PalabrasClaves), "Id", "Descripcion");
        }


        #endregion
        #region Autores

        void LlenarListaAutores()
        {
            ControlManager.LlenarLista(lstAutores, MaterialAcademicoOwner.Autores, string.Empty, string.Empty);
        }

        #endregion
        #endregion
        #endregion
        #region Solapas
        #region Datos del contenido del material

        #region Combos


        void LlenarComboRegion(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlRegion, (new RegionManejador()).GetList(), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboPais(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlPais, (new PaisManejador()).GetByRegion(ddlRegion.SelectedValue), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboCiudad(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlCiudad, (new CiudadManejador()).GetByPais(ddlPais.SelectedValue), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboSector(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlSector, (new SectorEspecificoManager()).GetList(), "Id", "DescripcionDetallada", valorInicial);
        }

        void LlenarComboIndustria(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlIndustria, (new IndustriaManager()).GetBySector(ddlSector.SelectedValue != ControlManager.ComboValorExtra ? (new SectorEspecificoManager()).Get(int.Parse(ddlSector.SelectedValue)) : null), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboFacturacionAnual(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlFacturacionAnual, (new FacturacionAnualManager()).GetList(), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboCantEmpleados(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlCantidadEmpleados, (new CantidadEmpleadosManager()).GetList(), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboFuente(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlFuenteContexto, (new FuenteContextoManager()).GetList(), "Id", "Descripcion", valorInicial);
        }

        void LlenarComboAutorizacionEmpresaProfesor(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlAutorizacionEmpresaProf, "True,False", "Sí,No", ControlManager.ComboElementoExtra.NoAplica, valorInicial);
        }


        #endregion

        #endregion
        #region Delegados

        #region TextBoxes

        void LlenarTextboxDelegado()
        {
            try
            {
                StringBuilder srt = new StringBuilder();
                srt.Append("$(function() {var availableTags = [");
                srt.Append(StringDesdeLista(ListaStringDesdeLista(Personas)));
                srt.Append("];$(\"#" + txtBuscadorPersona.ClientID + "\").autocomplete({max: 10,source: availableTags});});");
                ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), srt.ToString(), true);

                /*
                StringBuilder srtA = new StringBuilder();
                srtA.Append("$(function() {var availableTags = [");
                srtA.Append(StringDesdeLista(ListaStringDesdeLista(Personas)));
                srtA.Append("];$(\"#" + txtBuscadorAutor.ClientID + "\").autocomplete({max: 10,source: availableTags});});");
                ScriptManager.RegisterStartupScript(this, this.GetType(), new Guid().ToString(), srtA.ToString(), true);
                 */
            }
            catch (Exception)
            {

                throw;
            }
        }

        void LlenarTextboxCreador()
        {
            Persona creador;
            if (MaterialAcademicoOwner.IdPersonaCreacion != 0)
                creador = (new PersonaManager()).Get(MaterialAcademicoOwner.IdPersonaCreacion);
            else
                creador = (new PersonaManager()).GetByUsuarioNT((new BusinessLogic.Security.SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
            if (creador != null)
            {
                if (MaterialAcademicoOwner.IdPersonaCreacion == 0)
                    MaterialAcademicoOwner.IdPersonaCreacion = creador.Id;
                txtPersonaCreacion.Text = creador.PrimerNombre;
                if (creador.SegundoNombre != string.Empty)
                    txtPersonaCreacion.Text += " " + creador.SegundoNombre;
                txtPersonaCreacion.Text += " " + creador.Apellidos;
            }
        }

        #endregion
        #region Grillas

        bool AsignarDelegado()
        {
            Persona nuevaPersona = (new PersonaManager()).GetSearchAutoCompletar(Personas, txtBuscadorPersona.Value);
            if (nuevaPersona != null && !ExisteDelegado(nuevaPersona))
            {
                MaterialAcademicoOwner.PersonasDelegado.Add(nuevaPersona);
                return true;
            }
            return false;
        }

        bool ExisteDelegado(Persona persona)
        {
            var _result = from p in MaterialAcademicoOwner.PersonasDelegado
                          where p.Id == persona.Id
                          select p;

            return _result.Count() > 0;
        }

        void QuitarDelegado(int idPersona)
        {
            var _result = from p in MaterialAcademicoOwner.PersonasDelegado
                          where p.Id == idPersona
                          select p;

            if (_result.Count() > 0)
            {
                MaterialAcademicoOwner.PersonasDelegado.Remove(_result.ElementAt(0));
                LlenarGrillaDelegados();
            }
        }

        void LlenarGrillaDelegados()
        {
            ControlManager.LlenarGrilla(grdDelegados, MaterialAcademicoOwner.PersonasDelegado);
        }

        #endregion

        #endregion
        #region Autoría
        #region Combos

        void LlenarComboMencion()
        {
            ControlManager.LlenarCombo(ddlMencion, (new MencionManager()).GetList(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Vacio);
        }

        #endregion
        #region Textboxes

        void LlenarTextboxAutor()
        {
            try
            {
                StringBuilder srt = new StringBuilder();
                srt.Append("$(function() {var availableTags2 = [");
                srt.Append(StringDesdeLista(ListaStringDesdeLista(Personas)));
                srt.Append("];$(\"#" + txtBuscadorAutor.ClientID + "\").autocomplete({max: 10,source: availableTags2});});");
                ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), srt.ToString(), true);
            }
            catch (Exception)
            {

                throw;
            }
        }


        #endregion
        #region Grillas

        //bool AsignarAutor()
        void AsignarAutor()
        {
            var persona = ValidarObtenerAutor();
            var idDear = 0;
            var dear = string.Empty;
            Dear dEntity = null;

            if (persona.Id_Dear != null)
                dEntity = (new DearManager()).Get(persona.Id_Dear.Value);

            if (cboDear.SelectedValue != "0")
                dEntity = (new DearManager()).Get(int.Parse(cboDear.SelectedValue));

            if (dEntity != null)
            {
                idDear = dEntity.Id;
                dear = dEntity.DescripcionEspanol;
            }

            if (idDear == 0)
                throw new Exception("Debe seleccionar una abreviatura para la persona seleccionada");

            (new MaterialAcademicoManager()).NuevaAutoria(MaterialAcademicoOwner, Convert.ToInt32(ddlMencion.SelectedValue), persona.Id, DateTime.Now, txtObservacionesAutor.Text, idDear, dear);
            cboDear.SelectedValue = "0";
        }

        /// <summary>
        /// Valida el autor seleccionado y lo obtiene desde PersonaManager
        /// </summary>
        Persona ValidarObtenerAutor()
        {
            if (ddlMencion.SelectedValue == ControlManager.ComboValorExtra)
                throw new Exception("Debe seleccionar una mención");

            var persona = (new PersonaManager()).GetSearchAutoCompletar(Personas, txtBuscadorAutor.Value);

            if (persona == null)
                throw new Exception("No se encuentra la persona seleccionada");

            return persona;
        }

        void EditarAutorProf()
        {
            foreach (GridViewRow row in grdAutoria.Rows)
            {
                HiddenField idAutoria = row.FindControl("hfIf") as HiddenField;
                CheckBox _chk = row.FindControl("grdchkFirmaSecionProf") as CheckBox;

                var _result = from a in MaterialAcademicoOwner.Autorias
                              where a.Id.ToString() == idAutoria.Value
                              select a;

                if (_result.Count() > 0)
                    _result.ElementAt(0).ContratoFirmadoCheckProf = _chk.Checked;
            }

            foreach (GridViewRow row in grdContratosCesion.Rows)
            {
                CheckBox _chk = row.FindControl("grdchkFirmaSecionPI") as CheckBox;
                HiddenField idAutoria = row.FindControl("hfIf") as HiddenField;

                var _result = from a in MaterialAcademicoOwner.Autorias
                              where a.Id.ToString() == idAutoria.Value
                              select a;

                if (_result.Count() > 0)
                    _result.ElementAt(0).ContratoFirmadoCheckPI = _chk.Checked;
            }
        }

        bool QuitarAutor(int idAutoria)
        {
            var _result = from a in MaterialAcademicoOwner.Autorias
                          where a.Id == idAutoria
                          select a;

            if (_result.Count() > 0)
            {
                MaterialAcademicoOwner.Autorias.Remove(_result.ElementAt(0));
                int i = 1;
                foreach (Autoria au in MaterialAcademicoOwner.Autorias)
                {
                    au.Orden = i;
                    i++;
                }
                return true;
            }
            return false;
        }

        bool SubirAutor(int idAutoria)
        {
            Autoria miAutoria = null;
            Autoria otraAutoria = null;
            var _result = from a in MaterialAcademicoOwner.Autorias
                          where a.Id == idAutoria
                          select a;

            if (_result.Count() > 0)
                miAutoria = _result.ElementAt(0);

            if (miAutoria != null)
            {
                if (miAutoria.Orden != MaterialAcademicoOwner.Autorias.First().Orden)
                {
                    // busca la autoria q le anterior
                    otraAutoria = MaterialAcademicoOwner.Autorias.ElementAt((int)miAutoria.Orden - 2);
                    otraAutoria.Orden += +1;
                    miAutoria.Orden += -1;
                    return true;
                }
                //(new MaterialAcademicoManager()).ModificarOrden(MaterialAcademicoOwner, miAutoria, true);
            }
            return false;
        }

        bool BajarAutor(int idAutoria)
        {
            Autoria miAutoria = null;
            Autoria otraAutoria = null;
            var _result = from a in MaterialAcademicoOwner.Autorias
                          where a.Id == idAutoria
                          select a;

            if (_result.Count() > 0)
                miAutoria = _result.ElementAt(0);

            if (miAutoria != null)
            {
                if (miAutoria.Orden != MaterialAcademicoOwner.Autorias.Last().Orden)
                {
                    // busca la autoria q le sigue 
                    otraAutoria = MaterialAcademicoOwner.Autorias.ElementAt((int)miAutoria.Orden);
                    otraAutoria.Orden += -1;
                    miAutoria.Orden += +1;
                    return true;
                }
                //(new MaterialAcademicoManager()).ModificarOrden(MaterialAcademicoOwner, miAutoria, false);
            }
            return false;
        }

        void LlenarGrillaAutoria()
        {
            ControlManager.LlenarGrilla(grdAutoria, MaterialAcademicoOwner.Autorias);
            VisualizarColumnaContratoCesion(grdAutoria, ddlTipoMaterial, ddlOrigen);
            VisualizarRegistracion(tabRegistracion, MaterialAcademicoOwner, ddlTipoMaterial);
        }

        #endregion

        void LimpiarCamposAutoria()
        {
            txtBuscadorAutor.Value = string.Empty;
            ddlMencion.SelectedValue = ControlManager.ComboValorExtra;
            txtObservacionesAutor.Text = string.Empty;
        }

        #endregion
        #region Material Relacionado

        #region Grillas

        void AsignarMaterialesRelacionados()
        {
            for (int i = 0; i < IdMaterialesSeleccionados.Count; i++)
                AsignarMaterialRelacionado(IdMaterialesSeleccionados[i]);
            IdMaterialesSeleccionados = new List<int>();
        }

        bool AsignarMaterialRelacionado(int idMaterialRelacionado)
        {
            bool asignoBien = false;
            if ((from MR in MaterialAcademicoOwner.MaterialRelacionado
                 where MR.IdMaterialAcademicoPrincipal == MaterialAcademicoOwner.Id
                 && MR.IdMAterialAcademicoRelacion == idMaterialRelacionado
                 select MR).Count() == 0)
            {
                MaterialAcademico materialRelacionado = (new MaterialAcademicoManager()).Get(idMaterialRelacionado);
                if (materialRelacionado != null)
                {
                    TipoMaterial tipoMaterialRelacionado = (new TipoMaterialManager()).Get(materialRelacionado.IdTipoMaterial);
                    if (tipoMaterialRelacionado != null)
                        MaterialAcademicoOwner.MaterialRelacionado.Add(MaterialRelacionado.NuevoMaterial(ID, idMaterialRelacionado, tipoMaterialRelacionado.Descripcion, materialRelacionado.Codigo, materialRelacionado.Titulo));
                    asignoBien = true;
                }
            }
            else
            {
                //MostrarAlerta("El material ya se encuentra relacionado");
            }
            return asignoBien;
        }

        bool QuitarMaterialRelacionado(int idMaterialRelacionado)
        {
            var _result = from m in MaterialAcademicoOwner.MaterialRelacionado
                          where m.IdMAterialAcademicoRelacion == idMaterialRelacionado
                          select m;

            if (_result.Count() > 0)
            {
                MaterialAcademicoOwner.MaterialRelacionado.Remove(_result.ElementAt(0));
                return true;
            }
            return false;
        }

        void LlenarGrillaMaterialRelacionado()
        {
            ControlManager.LlenarGrilla(grdMaterialRelacionado, MaterialAcademicoOwner.MaterialRelacionado);
        }

        #endregion

        #endregion
        #region Documentos

        #region FileUpload

        void MostrarDocumento()
        {
            if (MaterialAcademicoOwner.Documento != null)
            {
                Response.Clear();
                Response.Charset = string.Empty;
                Response.ContentType = MaterialAcademicoOwner.DocumentoExtension;
                Response.AddHeader("Content-Disposition", "attachment;filename=" + MaterialAcademicoOwner.DocumentoNombre);
                Response.Charset = "ISO-8859-1";
                Response.BinaryWrite((byte[])MaterialAcademicoOwner.Documento);
                Response.End();
            }
        }

        void MostrarDocumentoPDF()
        {
            if (MaterialAcademicoOwner.DocumentoPDF != null)
            {
                string _passEdicion = System.Configuration.ConfigurationSettings.AppSettings["MARCA_PASS_EDIT"];
                string _passApertura = System.Configuration.ConfigurationSettings.AppSettings["MARCA_PASS_OPEN"];
                string directorioDestino = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_DESTINO_ENVIO"];
                string directorioOrigenIESE = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE"];

                Origen origen = (new OrigenManejador()).Get(MaterialAcademicoOwner.IdOrigen);
                if (origen.Descripcion.ToUpper() == "HARVARD")
                {
                    MostrarAlerta("Recuerde que los materiales Origen Harvard debe solicitarlos al área de Centro de Copiado.");
                    return;
                }
                var pathIese = "";
                if (origen.Descripcion.ToUpper() == "IESE" && (MaterialAcademicoOwner.IdTipoMaterial.ToString(CultureInfo.InvariantCulture).Equals(WebConfigEntity.GetValueByKay(KEYs.CASO_TIPO_MATERIAL_ID))
                            || MaterialAcademicoOwner.IdTipoMaterial.ToString(CultureInfo.InvariantCulture).Equals(WebConfigEntity.GetValueByKay(KEYs.NOTA_TECNICA_TIPO_MATERIAL_ID))))
                {
                    pathIese = System.Configuration.ConfigurationSettings.AppSettings["MATERIAL_IESE_DEFAULT"];

                    if (!File.Exists(pathIese))
                    {
                        MostrarAlerta("El Archivo PDF del IESE no existe en el Repositorio.");
                        return;
                    }
                }

                string docName = MaterialAcademicoOwner.DocumentoNombre.Split(char.Parse("."))[0];
                Response.Clear();
                Response.Charset = string.Empty;
                //aca valida  
                SecurityManager SM = new SecurityManager();
                DataAccess.RolDataAccess RDA = new DataAccess.RolDataAccess();
                if (RDA.GetListByNombre("Consulta").Count > 0)
                {
                    if (SM.GetGroupByUser(User.Identity.Name).Contains((RDA.GetListByNombre("Consulta")[0].Nombre)))
                    {
                        byte[] ms = MarcaDeAgua.AgregarMarcaSoloLectura(MaterialAcademicoOwner.DocumentoPDF, User.Identity.Name + ": Material exclusivo para la previsualización dentro de LUMINI - Todos los Derechos Reservados.", true, true, false, false, true, true, false, true, _passEdicion, _passApertura, directorioDestino, pathIese);

                        Response.ContentType = "application/pdf";
                        Response.AddHeader("Content-Disposition", "attachment;filename=" + docName + ".pdf");
                        Response.Charset = "ISO-8859-1";
                        Response.BinaryWrite(ms);
                        return;
                    }
                    else
                    {
                        Response.ContentType = "application/pdf";
                        Response.Charset = "ISO-8859-1";
                        Response.AddHeader("Content-Disposition", "attachment;filename=" + docName + ".pdf");
                        if (!string.IsNullOrEmpty(pathIese))
                        {
                            var pdfDoc = Lumini_PDF_Encryptation.MarcaDeAgua.Open(pathIese, _passEdicion);
                            var outputStream = new MemoryStream();
                            pdfDoc.Save(outputStream);
                            Response.BinaryWrite(outputStream.GetBuffer());
                        }
                        else
                            Response.BinaryWrite((byte[])MaterialAcademicoOwner.DocumentoPDF);
                    }
                }
            }
        }
        #endregion

        #endregion
        #region Versionado

        void LlenarGrillaVersionado()
        {
            ControlManager.LlenarGrilla(grdVersionado, (new MaterialAcademicoManager()).GetVersiones(MaterialAcademicoOwner.Id));
        }

        #endregion
        #region Registración

        #region Combos

        void LlenarComboAutorizacionEmpresaPI(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlAutorizacionEmpresaPI, "True,False", "Sí,No", ControlManager.ComboElementoExtra.NoAplica, valorInicial);
        }

        void LlenarComboAutorizacionUsoPI(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlAutorizacionUsoPI, "True,False", "Sí,No", ControlManager.ComboElementoExtra.NoAplica, valorInicial);
        }

        void LlenarComboResguardoTitulo(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlResguardoTitulo, "True,False", "Sí,No", ControlManager.ComboElementoExtra.NoAplica, valorInicial);
        }

        void LlenarComboResguardoObra(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlResguardoObra, "True,False", "Sí,No", ControlManager.ComboElementoExtra.NoAplica, valorInicial);
        }

        #endregion Combos


        #region Grillas

        void LlenarGrillaContratosCesion()
        {
            ControlManager.LlenarGrilla(grdContratosCesion, MaterialAcademicoOwner.Autorias);
            VisualizarColumnaContratoCesion(grdContratosCesion, ddlTipoMaterial, ddlOrigen);
        }

        bool EditarAutorPI(int idAutoria, bool contratoFirmadoPI)
        {
            var _result = from a in MaterialAcademicoOwner.Autorias
                          where a.Id == idAutoria
                          select a;

            if (_result.Count() > 0)
            {
                _result.ElementAt(0).ContratoFirmadoCheckPI = contratoFirmadoPI;
                return true;
            }
            return false;
        }

        #endregion Grillas


        #endregion
        #region Foto

        void MostrarFoto()
        {
            if (MaterialAcademicoOwner.Foto != null)
            {
                Response.Clear();
                Response.Charset = string.Empty;
                Response.ContentType = MaterialAcademicoOwner.FotoExtension;
                Response.AddHeader("Content-Disposition", "attachment;filename=foto.jpg");
                Response.Charset = "ISO-8859-1";
                Response.BinaryWrite((byte[])MaterialAcademicoOwner.Foto);
                Response.End();
            }
        }

        #endregion
        #endregion
        #endregion
        #region Otras funciones

        //Habría que agregarle un parametro (separador) y utilizarla como una funcion generica
        protected List<string> ListaStringDesdeLista(IList<Persona> listaPersonas)
        {
            try
            {
                List<string> response = new List<string>();

                foreach (Persona persona in listaPersonas)
                {
                    if (persona.SegundoNombre != null && persona.SegundoNombre != string.Empty)
                        response.Add(persona.Apellidos + ", " + persona.PrimerNombre + " " + persona.SegundoNombre);
                    else
                        response.Add(persona.Apellidos + ", " + persona.PrimerNombre);
                }

                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        //Habría que agregarle un parametro (separador) y utilizarla como una funcion generica
        protected string StringDesdeLista(List<string> lista)
        {
            try
            {
                StringBuilder str = new StringBuilder();
                bool primero = true;
                foreach (string texto in lista)
                {
                    if (primero)
                    {
                        str.Append("\"" + texto + "\"");
                        primero = false;
                    }
                    else
                        str.Append(", \"" + texto + "\"");
                }
                return str.ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }

        void VolverAListado()
        {
            Response.RedirectLocation = "BusquedaMaterialAcademico.aspx";
            Response.Redirect("BusquedaMaterialAcademico.aspx");
        }

        void VolverAEdicionMaterialAcademico()
        {
            pageRefreshUnLoad();
            Response.RedirectLocation = "MaterialesAcademicosEditar.aspx";
            Response.Redirect(string.Format("./MaterialesAcademicosEditar.aspx?{0}={1}", EnumQueryStringPatameters.id, MaterialAcademicoOwner.Id), false);
        }

        public void Grabar()
        {
            EditarAutorProf();
            Save(MaterialAcademicoOwner, txtAbstract.Text, chkActivo.Checked, txtAlfabetizacion.Text, ddlAutorizacionEmpresaPI.SelectedValue, ddlAutorizacionEmpresaProf.SelectedValue,
                                ddlAutorizacionUsoPI.SelectedValue, chkAutorizacionUsoProf.Checked, txtCatalogacion.Text, txtCodigo.Text, MaterialAcademicoOwner.Documento, MaterialAcademicoOwner.DocumentoPDF,
                                txtEmpresaProtagonista.Text, rdpFechaCatalogacionCopyright.SelectedDate, rdpFechaEscritura.SelectedDate, rdpFechaImpresionACES.SelectedDate,
                                rdpFechaOcurrencia.SelectedDate, rdpFechaRevisionActualizacion.SelectedDate, new DateTime(1900, 1, 1), ddlCantidadEmpleados.SelectedValue, ddlCiudad.SelectedValue,
                                ddlFacturacionAnual.SelectedValue, ddlFuenteContexto.SelectedValue, ddlIdioma.SelectedValue, ddlIndustria.SelectedValue, ddlOrigen.SelectedValue, ddlPais.SelectedValue, MaterialAcademicoOwner.IdPersonaCreacion,
                                ddlRegion.SelectedValue, ddlTipoMaterial.SelectedValue, ddlTipoTituloAplicacion.SelectedValue, txtISBN.Text, string.Empty,
                                chkMaterialProvisorio.Checked, txtNroPaginas.Text, MaterialAcademicoOwner.NumeroMaterial, txtObservaciones.Text, txtPaginaDesde.Text, txtPaginaHasta.Text, ddlResguardoObra.SelectedValue,
                                ddlResguardoTitulo.SelectedValue, MaterialAcademicoOwner.TiempoProcesoPublicacion, chkTieneConvenio.Checked, txtTitulo.Text, txtVersion.Text, chkRegeneraDoc.Checked, txtURL.Text, chkNovedad.Checked, chkDestacado.Checked, chkExcluyeNovedad.Checked, chkComercializable.Checked);
        }

        public void Grabar(bool bRequierePDF)
        {
            EditarAutorProf();
            Save(MaterialAcademicoOwner, txtAbstract.Text, chkActivo.Checked, txtAlfabetizacion.Text, ddlAutorizacionEmpresaPI.SelectedValue, ddlAutorizacionEmpresaProf.SelectedValue,
                                ddlAutorizacionUsoPI.SelectedValue, chkAutorizacionUsoProf.Checked, txtCatalogacion.Text, txtCodigo.Text, MaterialAcademicoOwner.Documento, MaterialAcademicoOwner.DocumentoPDF,
                                txtEmpresaProtagonista.Text, rdpFechaCatalogacionCopyright.SelectedDate, rdpFechaEscritura.SelectedDate, rdpFechaImpresionACES.SelectedDate,
                                rdpFechaOcurrencia.SelectedDate, rdpFechaRevisionActualizacion.SelectedDate, new DateTime(1900, 1, 1), ddlCantidadEmpleados.SelectedValue, ddlCiudad.SelectedValue,
                                ddlFacturacionAnual.SelectedValue, ddlFuenteContexto.SelectedValue, ddlIdioma.SelectedValue, ddlIndustria.SelectedValue, ddlOrigen.SelectedValue, ddlPais.SelectedValue, MaterialAcademicoOwner.IdPersonaCreacion,
                                ddlRegion.SelectedValue, ddlTipoMaterial.SelectedValue, ddlTipoTituloAplicacion.SelectedValue, txtISBN.Text, string.Empty,
                                chkMaterialProvisorio.Checked, txtNroPaginas.Text, MaterialAcademicoOwner.NumeroMaterial, txtObservaciones.Text, txtPaginaDesde.Text, txtPaginaHasta.Text, ddlResguardoObra.SelectedValue,
                                ddlResguardoTitulo.SelectedValue, MaterialAcademicoOwner.TiempoProcesoPublicacion, chkTieneConvenio.Checked, txtTitulo.Text, txtVersion.Text, chkRegeneraDoc.Checked, txtURL.Text, chkNovedad.Checked, chkDestacado.Checked, chkExcluyeNovedad.Checked, bRequierePDF, chkComercializable.Checked);
        }

        #endregion
    }
}
