using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using Lumini.DataAccess;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.BusinessLogic.EnviosDRM;
using System.IO;


namespace Lumini
{
    public partial class BusquedaMaterialAcademico : PageControllers.BusquedaMaterialAcademicoControllers
    {
        public List<PageControllers.FiltroEntity> filtroRefinado
        {
            get { return (List<PageControllers.FiltroEntity>)Session["fr"]; }
            set { Session.Add("fr", value); }
        }
        private List<int> idsDrmManual
        {
            get { return (Session["drmmanual"] != null) ? ((List<int>)Session["drmmanual"]) : (new List<int>()); }
            set { Session.Add("drmmanual", value); }
        }

        public List<PageControllers.FitroEntityHeader> filtroCabecera
        {
            get { return (List<PageControllers.FitroEntityHeader>)Session["fc"]; }
            set { Session.Add("fc", value); }
        }       
               

        protected void Page_Load(object sender, EventArgs e)
        {
            txtBuscar.Attributes.Add("onKeyPress", "txtBuscar_onKeyPress(this, event)");
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            btnAgregar.Click += new ImageClickEventHandler(btnAgregar_Click);
            btnLimpiar.Click += new ImageClickEventHandler(btnLimpiar_Click);
            grdAreaAcademica.RowDeleting += new GridViewDeleteEventHandler(grdAreaAcademica_RowDeleting);            
            grdAreaAcademica.SelectedIndexChanging += new GridViewSelectEventHandler(grdAreaAcademica_SelectedIndexChanging);
            grdAreaAcademica.PageIndexChanging += new GridViewPageEventHandler(grdAreaAcademica_PageIndexChanging);            
            grdTipoMaterial.RowDeleting += new GridViewDeleteEventHandler(grdTipoMaterial_RowDeleting);
            grdTipoMaterial.SelectedIndexChanging += new GridViewSelectEventHandler(grdTipoMaterial_SelectedIndexChanging);
            grdTipoMaterial.PageIndexChanging += new GridViewPageEventHandler(grdTipoMaterial_PageIndexChanging);
            grdOrigen.RowDeleting += new GridViewDeleteEventHandler(grdOrigen_RowDeleting);
            grdOrigen.SelectedIndexChanging += new GridViewSelectEventHandler(grdOrigen_SelectedIndexChanging);
            grdOrigen.PageIndexChanging += new GridViewPageEventHandler(grdOrigen_PageIndexChanging);
            grdIdioma.RowDeleting += new GridViewDeleteEventHandler(grdIdioma_RowDeleting);
            grdIdioma.SelectedIndexChanging += new GridViewSelectEventHandler(grdIdioma_SelectedIndexChanging);
            grdIdioma.PageIndexChanging += new GridViewPageEventHandler(grdIdioma_PageIndexChanging);
            grdIndustria.RowDeleting += new GridViewDeleteEventHandler(grdIndustria_RowDeleting);
            grdIndustria.SelectedIndexChanging += new GridViewSelectEventHandler(grdIndustria_SelectedIndexChanging);
            grdIndustria.PageIndexChanging += new GridViewPageEventHandler(grdIndustria_PageIndexChanging);
            grdAutores.RowDeleting += new GridViewDeleteEventHandler(grdAutores_RowDeleting);
            grdAutores.SelectedIndexChanging += new GridViewSelectEventHandler(grdAutores_SelectedIndexChanging);
            grdAutores.PageIndexChanging += new GridViewPageEventHandler(grdAutores_PageIndexChanging);
            grdMateialAcademico.SelectedIndexChanging += new GridViewSelectEventHandler(grdMateialAcademico_SelectedIndexChanging);
            grdMateialAcademico.PageIndexChanging += new GridViewPageEventHandler(grdMateialAcademico_PageIndexChanging);
            grdMateialAcademico.RowUpdating += new GridViewUpdateEventHandler(grdMateialAcademico_RowUpdating);
            grdMateialAcademico.RowDeleting += new GridViewDeleteEventHandler(grdMateialAcademico_RowDeleting);
        
            LoadSecurity(HttpContext.Current.User.Identity.Name);
            PermitirAlta(btnAgregar);
            if(Request.QueryString[EnumQueryStringPatameters.ocultarHeader.ToString()]!=null)
                btnAgregar.Visible = false;

            CrearFiltroCabecera();

            MostrarPanelPropiedadIntelectual();
            if (!IsPostBack)
            {
                if(filtroRefinado==null)
                    AdminFilter();

                CargarCombos();
                CargarFiltroCabecera();
                CargarListas();
            }
        }    
        

        void grdMateialAcademico_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                HiddenField _id = grdMateialAcademico.Rows[e.RowIndex].FindControl("maid") as HiddenField;

                if (_id.Value != null)
                {
                    BPM.Manager.Borrador((new MaterialAcademicoManager()).Get(int.Parse(_id.Value)), (new BusinessLogic.Security.SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                    CargarListas();
                }
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.BPM, Modulos.BusquedaMaterialAcademico);
                MostrarAlerta(ex.Message);
            }
        }        

        void grdAutores_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdAutores.PageSize = 200;
            CargarListas();
        }

        void grdIndustria_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //grdIndustria.PageIndex = e.NewPageIndex;
            grdIndustria.AllowPaging = false;
            CargarListas();
        }

        void grdIdioma_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //grdIdioma.PageIndex = e.NewPageIndex;
            grdIdioma.AllowPaging = false;
            CargarListas();
        }

        void grdOrigen_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //grdOrigen.PageIndex = e.NewPageIndex;
            grdOrigen.AllowPaging = false;
            CargarListas();
        }

        void grdTipoMaterial_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //grdTipoMaterial.PageIndex = e.NewPageIndex;
            grdTipoMaterial.AllowPaging = false;
            CargarListas();
        }

        void grdMateialAcademico_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            HiddenField _id     = grdMateialAcademico.Rows[e.RowIndex].FindControl("maid") as HiddenField;
            
            if (_id.Value != null)
                if (Request.QueryString[EnumQueryStringPatameters.isDRMmanual.ToString()] != null)
                {
                    if (idsDrmManual.Count == 0)
                        idsDrmManual = new List<int>();
                      
                    HiddenField _titulo = grdMateialAcademico.Rows[e.RowIndex].FindControl("hTitulo") as HiddenField;
                    if (idsDrmManual.Exists(i => i.ToString() == _id.Value))
                        MostrarAlerta("El material \"" + _titulo.Value.ToString() + "\" ya se encuentra agregado.");
                    else
                    {
                        MaterialAcademico material = (new MaterialAcademicoManager()).Get(int.Parse(_id.Value));
                        string origen = new MaterialDRMManager().GetOrigen(material.Id.ToString());

                        if (material.DocumentoPDF == null)
                        {
                            MostrarAlerta("¡Error! El material seleccionado no tiene el correspondiente PDF generado en la Ficha.");
                        }
                        else
                        {
                            if (origen == "IESE" && (material.TipoMaterial.ToString() == "Nota Técnica" || material.TipoMaterial.ToString() == "Caso"))
                            {
                                var pathIESE = ConfigurationSettings.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE_APERTURA"] + Convert.ToInt32(material.Id).ToString() + ".pdf";
                                if (!File.Exists(pathIESE))
                                    MostrarAlerta("¡Error! Primero se debe enviar el PDF del IESE a Mantenimiento de Aplicaciones para ser subido a la plataforma.");
                                else
                                {
                                    idsDrmManual.Add(int.Parse(_id.Value));
                                    MostrarAlerta("El material \"" + _titulo.Value.ToString() + "\" ha sido seleccionado.");
                                }
                            }
                            else
                            {
                                idsDrmManual.Add(int.Parse(_id.Value));
                                MostrarAlerta("El material \"" + _titulo.Value.ToString() + "\" ha sido seleccionado.");
                            }
                        }
                    }
                }
                else
                {
                    ((List<int>)Session["idMS"]).Add(int.Parse(_id.Value));
                }
        }

        void grdAreaAcademica_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            //grdAreaAcademica.PageIndex = e.NewPageIndex;
            grdAreaAcademica.AllowPaging = false;
            CargarListas();
        }

        void grdMateialAcademico_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdMateialAcademico.PageIndex = e.NewPageIndex;
            CargarListas();
        }

        void btnAgregar_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("./MaterialesAcademicosEditar.aspx#titulo");
        }

        void grdMateialAcademico_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _id = grdMateialAcademico.Rows[e.NewSelectedIndex].FindControl("maid") as HiddenField;
            if (_id == null)
                return;

            Response.Redirect(string.Format("./MaterialesAcademicosEditar.aspx?{0}={1}#titulo", EnumQueryStringPatameters.id.ToString(), _id.Value));
        }

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            CargarListas();
            GuardarFiltroCabecera();
        }
        
        void btnLimpiar_Click(object sender, ImageClickEventArgs e)
        {
            txtBuscar.Text = String.Empty;
            
            if(Request.QueryString[EnumQueryStringPatameters.busquedaasignacion.ToString()]==null)
                ddlEstado.SelectedIndex= -1;

            ddlActividad.SelectedIndex = 2;
            filtroRefinado[0].Id = 0;
            filtroRefinado[1].Id = 0;
            filtroRefinado[2].Id = 0;
            filtroRefinado[3].Id = 0;
            filtroRefinado[4].Id = 0;
            filtroRefinado[5].Id = 0;
            CHKsoloTitulo.Checked = false;
            
            CargarListas();
            GuardarFiltroCabecera();
        }

        void grdAutores_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _id = grdAutores.Rows[e.NewSelectedIndex].FindControl("auid") as HiddenField;
            ImageButton btn = grdAutores.Rows[e.NewSelectedIndex].FindControl("btnClear") as ImageButton;
            if (_id.Value == null)
            {
                MostrarAlerta("Debe elegir una opción");
                return;
            }

            filtroRefinado[5].Id = int.Parse(_id.Value);
            CargarListas();
        }

        void grdAutores_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ImageButton btn = grdAutores.Rows[e.RowIndex].FindControl("btnClear") as ImageButton;
            filtroRefinado[5].Id = 0;
            CargarListas();
        }

        void grdIndustria_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _id = grdIndustria.Rows[e.NewSelectedIndex].FindControl("inid") as HiddenField;
            ImageButton btn = grdIndustria.Rows[e.NewSelectedIndex].FindControl("btnClear") as ImageButton;
            if (_id.Value == null)
            {
                MostrarAlerta("Debe elegir una opción");
                return;
            }

            filtroRefinado[4].Id = int.Parse(_id.Value);
            CargarListas();
        }

        void grdIndustria_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ImageButton btn = grdIndustria.Rows[e.RowIndex].FindControl("btnClear") as ImageButton;
            filtroRefinado[4].Id = 0;
            CargarListas();
        }

        void grdIdioma_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _id = grdIdioma.Rows[e.NewSelectedIndex].FindControl("idid") as HiddenField;
            ImageButton btn = grdIdioma.Rows[e.NewSelectedIndex].FindControl("btnClear") as ImageButton;
            if (_id.Value == null)
            {
                MostrarAlerta("Debe elegir una opción");
                return;
            }

            filtroRefinado[3].Id = int.Parse(_id.Value);
            CargarListas();
        }

        void grdIdioma_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ImageButton btn = grdIdioma.Rows[e.RowIndex].FindControl("btnClear") as ImageButton;
            filtroRefinado[3].Id = 0;
            CargarListas();
        }

        void grdOrigen_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _id = grdOrigen.Rows[e.NewSelectedIndex].FindControl("orid") as HiddenField;
            ImageButton btn = grdOrigen.Rows[e.NewSelectedIndex].FindControl("btnClear") as ImageButton;
            if (_id.Value == null)
            {
                MostrarAlerta("Debe elegir una opción");
                return;
            }

            filtroRefinado[2].Id = int.Parse(_id.Value);
            CargarListas();
        }

        void grdOrigen_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ImageButton btn = grdOrigen.Rows[e.RowIndex].FindControl("btnClear") as ImageButton;
            filtroRefinado[2].Id = 0;
            CargarListas();
        }

        void grdTipoMaterial_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _id = grdTipoMaterial.Rows[e.NewSelectedIndex].FindControl("tmid") as HiddenField;
            ImageButton btn = grdTipoMaterial.Rows[e.NewSelectedIndex].FindControl("btnClear") as ImageButton;
            if (_id.Value == null)
            {
                MostrarAlerta("Debe elegir una opción");
                return;
            }

            filtroRefinado[1].Id = int.Parse(_id.Value);
            CargarListas();
        }

        void grdTipoMaterial_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ImageButton btn = grdTipoMaterial.Rows[e.RowIndex].FindControl("btnClear") as ImageButton;
            filtroRefinado[1].Id = 0;
            CargarListas();
        }

        void grdAreaAcademica_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ImageButton btn = grdAreaAcademica.Rows[e.RowIndex].FindControl("btnClear") as ImageButton;
            filtroRefinado[0].Id = 0;
            CargarListas();
        }    

        void grdAreaAcademica_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            HiddenField _id = grdAreaAcademica.Rows[e.NewSelectedIndex].FindControl("aaid") as HiddenField;
            ImageButton btn = grdAreaAcademica.Rows[e.NewSelectedIndex].FindControl("btnClear") as ImageButton;
            if (_id.Value == null)
            {
                MostrarAlerta("Debe elegir una opción");
                return;
            }

            filtroRefinado[0].Id = int.Parse(_id.Value);
            CargarListas();
        }

        void CrearFiltroCabecera() {
            if (filtroCabecera == null)
            {
                filtroCabecera = new List<Lumini.PageControllers.FitroEntityHeader>();
                filtroCabecera.Add(PageControllers.FitroEntityHeader.NewFitroEntityHeader(string.Empty));
                filtroCabecera.Add(PageControllers.FitroEntityHeader.NewFitroEntityHeader(string.Empty));
                filtroCabecera.Add(PageControllers.FitroEntityHeader.NewFitroEntityHeader(string.Empty));
                filtroCabecera.Add(PageControllers.FitroEntityHeader.NewFitroEntityHeader(string.Empty));
            }
        }

        void CargarFiltroCabecera() {
            if (filtroCabecera != null)
            {
                txtBuscar.Text = filtroCabecera[0].Descripcion;
                if(filtroCabecera[1].Descripcion != string.Empty)
                    CHKsoloTitulo.Checked = Convert.ToBoolean(filtroCabecera[1].Descripcion);
                if (filtroCabecera[2].Descripcion != string.Empty)
                    ddlEstado.SelectedValue = filtroCabecera[2].Descripcion.ToString();
                if (filtroCabecera[3].Descripcion != string.Empty)
                    ddlActividad.SelectedValue = filtroCabecera[3].Descripcion.ToString();
            }
        }

        void GuardarFiltroCabecera() {
            if (filtroCabecera != null)
            {
                filtroCabecera[0].Descripcion = txtBuscar.Text;
                filtroCabecera[1].Descripcion = CHKsoloTitulo.Checked.ToString();
                filtroCabecera[2].Descripcion = ddlEstado.SelectedValue.ToString();
                filtroCabecera[3].Descripcion = ddlActividad.SelectedValue.ToString();
            }
        }

        void AdminFilter()
        {
            filtroRefinado = new List<Lumini.PageControllers.FiltroEntity>();
            filtroRefinado.Add(PageControllers.FiltroEntity.NewFiltroEntity(0, string.Empty, "AA"));
            filtroRefinado.Add(PageControllers.FiltroEntity.NewFiltroEntity(0, string.Empty, "TM"));
            filtroRefinado.Add(PageControllers.FiltroEntity.NewFiltroEntity(0, string.Empty, "OR"));
            filtroRefinado.Add(PageControllers.FiltroEntity.NewFiltroEntity(0, string.Empty, "ID"));
            filtroRefinado.Add(PageControllers.FiltroEntity.NewFiltroEntity(0, string.Empty, "IN"));
            filtroRefinado.Add(PageControllers.FiltroEntity.NewFiltroEntity(0, string.Empty, "AU"));
        }

        void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarListas();
            GuardarFiltroCabecera();
        }

        void CargarListas()
        {
            int _idPersonaLogon = (new PersonaManager()).GetByUsuarioNT(( new BusinessLogic.Security.SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name)).Id;
                 
            DataSet _dt = (new MaterialAcademicoManager()).GetBuscarMaterial(int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_MENCION_AUTOR)),
                                                                    txtBuscar.Text,
                                                                    (ddlEstado.SelectedValue.ToString() == "-1") ? null : (int?)int.Parse(ddlEstado.SelectedValue),
                                                                    int.Parse(ddlActividad.SelectedValue),
                                                                    int.Parse(ddlContratoCesion.SelectedValue),
                                                                    int.Parse(ddlResguardoTitulo.SelectedValue),
                                                                    int.Parse(ddlResguardoObra.SelectedValue),
                                                                    filtroRefinado[0].Id,
                                                                    filtroRefinado[1].Id,
                                                                    filtroRefinado[2].Id,
                                                                    filtroRefinado[3].Id,
                                                                    filtroRefinado[4].Id,
                                                                    filtroRefinado[5].Id,
                                                                    CHKsoloTitulo.Checked,
                                                                    PermitirVisualizarEstadosNoFinales(),
                                                                    _idPersonaLogon );

            ControlManager.LlenarGrilla(grdMateialAcademico, _dt.Tables[0]);
            ControlManager.LlenarGrilla(grdAreaAcademica, _dt.Tables[1]);
            ControlManager.LlenarGrilla(grdTipoMaterial, _dt.Tables[2]);
            ControlManager.LlenarGrilla(grdOrigen, _dt.Tables[3]);
            ControlManager.LlenarGrilla(grdIdioma, _dt.Tables[4]);
            ControlManager.LlenarGrilla(grdIndustria, _dt.Tables[5]);
            ControlManager.LlenarGrilla(grdAutores, _dt.Tables[6]);
            lblResultCount.Text = string.Format("Materiales encontrados: {0}", _dt.Tables[0].Rows.Count.ToString());

            visulaizarRelacionar(grdMateialAcademico);
            visualizarLinkCodigo(grdMateialAcademico);
        }

        void CargarCombos()
        {
            #region < código anterior al pedido de poder asignar cualquier material relacionado bugs1562 >
            /*
            if (Request.QueryString[EnumQueryStringPatameters.busquedaasignacion.ToString()] != null)
            {
                //Solo permito seleccionar estado publicado y publicado interior para los materiales relacionados
                ddlEstado.Items.Add((new ListItem(EnumEstadosDeProcesos.Estados.Publicado.ToString(), ((int)EnumEstadosDeProcesos.Estados.Publicado).ToString())));
                ddlEstado.Items.Add((new ListItem(EnumEstadosDeProcesos.Estados.Publicado_Interior.ToString(), ((int)EnumEstadosDeProcesos.Estados.Publicado_Interior).ToString())));
                ddlEstado.SelectedValue = ((int)EnumEstadosDeProcesos.Estados.Publicado).ToString();
            }
            else
            {
                ControlManager.LlenarCombo(ddlEstado, (new EstadoManager()).List(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Todos);
                ddlEstado.Items.Insert(1, (new ListItem("(Sin Estado)", "-1")));
            } 
             */

            ControlManager.LlenarCombo(ddlEstado, (new EstadoManager()).List(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Todos);
            ddlEstado.Items.Insert(1, (new ListItem("(Sin Estado)", "-1")));

            #endregion 

            ddlActividad.Items.Add((new ListItem("Activo", "1")));
            if (UserIsOwner())
            {
                ddlActividad.Items.Add((new ListItem("Inactivo", "0")));
                ddlActividad.Items.Add((new ListItem("(Todos)", "2")));
            }
            ddlActividad.SelectedValue = "1";

            ddlContratoCesion.Items.Add((new ListItem("Recibidos", "1")));
            ddlContratoCesion.Items.Add((new ListItem("Pendientes", "0")));
            ddlContratoCesion.Items.Add((new ListItem("(Todos)", "2")));
            ddlContratoCesion.SelectedValue = "2";

            ddlResguardoObra.Items.Add((new ListItem("SI", "1")));
            ddlResguardoObra.Items.Add((new ListItem("NO", "0")));
            ddlResguardoObra.Items.Add((new ListItem("(Todos)", "2")));
            ddlResguardoObra.SelectedValue = "2";

            ddlResguardoTitulo.Items.Add((new ListItem("SI", "1")));
            ddlResguardoTitulo.Items.Add((new ListItem("NO", "0")));
            ddlResguardoTitulo.Items.Add((new ListItem("(Todos)", "2")));
            ddlResguardoTitulo.SelectedValue = "2";
        }


        public string UniqueIDWithDollars(Control ctrl)
        {
            string sId = ctrl.UniqueID;
            if (sId == null)
            {
                return null;
            }
            if (sId.IndexOf(':') >= 0)
            {
                return sId.Replace(':', '$');
            }
            return sId;
        }

        private void MostrarPanelPropiedadIntelectual()
        {
            ActivarControlByRol(pnlPropiedadItelectual);
            //imgCollapsePI.Visible = pnlPropiedadItelectual.Visible;
        }
    }
}
