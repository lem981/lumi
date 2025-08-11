using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;

namespace Lumini
{
    public partial class TiposMaterial : PageControllers.TipoMaterialController
    {

        #region Constantes

        private const bool CARGAR_LISTA_AL_INICIO = true;

        #endregion
        #region Propiedades

        
        DataTable dtListado
        {
            get { return (DataTable)ViewState["dtListado"]; }
            set { ViewState["dtListado"] = value; }
        }
        
        string FiltroDescripcion
        {
            get { return (string)Session["FiltroDescripcionTM"]; }
            set { Session["FiltroDescripcionTM"] = value; }
        }

        bool CargarListaAlInicio
        {
            get { return CARGAR_LISTA_AL_INICIO; }
        }

        Modulos Modulo
        {
            get { return Modulos.TiposMaterial; }
        }

        #endregion
        #region Eventos del form

        #region Pagina

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Inicializacion();
                if (!IsPostBack)
                {
                    LoadSecurity(HttpContext.Current.User.Identity.Name);
                    CargarFiltro();
                    if (CargarListaAlInicio) CargarLista();
                }
            }
            catch (Exception ex) {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Botones

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            try{
                GuardarFiltro();
                grdListado.PageIndex = 0;
                CargarLista();
            }
            catch (Exception ex) {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void btnAgregar_Click(object sender, ImageClickEventArgs e)
        {
            try{
                AbrirPantallaABM();
            }
            catch (Exception ex) {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Grilla

        void grdListado_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try{
                grdListado.PageIndex = e.NewPageIndex;
                CargarLista();
            }
            catch (Exception ex) {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void grdListado_RowEditing(object sender, GridViewEditEventArgs e)
        {
            HiddenField _id = grdListado.Rows[e.NewEditIndex].FindControl("hfIf") as HiddenField;
            if(_id != null)
                AbrirPantallaABM(Convert.ToInt32(_id.Value));
        }

        #endregion

        #endregion
        #region Inicialización


        void Inicializacion()
        {
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            grdListado.PageIndexChanging += new GridViewPageEventHandler(grdListado_PageIndexChanging);
            grdListado.RowEditing += new GridViewEditEventHandler(grdListado_RowEditing);
        }


        #endregion
        #region Filtro

        void CargarFiltro()
        {
            txtDescripcion.Text = FiltroDescripcion;
        }

        void GuardarFiltro()
        {
            FiltroDescripcion = txtDescripcion.Text;
        }

        #endregion
        #region Carga de datos

        void CargarLista()
        {
            try
            {
                grdListado.DataSource = (new TipoMaterialManager()).GetDataSet(txtDescripcion.Text).Tables[0];
                dtListado = (DataTable)grdListado.DataSource;
                grdListado.DataBind();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Otras funciones


        void AbrirPantallaABM()
        {
            AbrirPantallaABM(0);
        }

        void AbrirPantallaABM(int id)
        {
            string pagina = "TiposMaterialEditar.aspx";
            if (id != 0)
                pagina += String.Format("?{0}={1}", EnumQueryStringPatameters.id.ToString(), id.ToString());
            Response.Redirect(pagina);
        }


        #endregion Otras funciones

    }
}
