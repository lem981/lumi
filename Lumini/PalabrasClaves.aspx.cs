using System;
using System.Collections;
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
using System.ServiceModel;
using Lumini.BusinessLogic;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;


namespace Lumini
{
    //public partial class PalabrasClaves : System.Web.UI.Page
    public partial class PalabrasClaves :  PaginaAbstracta
    {

        #region Propiedades


        DataTable dtListado
        {
            get { return (DataTable)ViewState["dtListado"]; }
            set { ViewState["dtListado"] = value; }
        }

        string FiltroDescripcion
        {
            get { return (string)Session["FiltroDescripcionRe"]; }
            set { Session["FiltroDescripcionRe"] = value; }
        }

        Modulos Modulo
        {
            get { return Modulos.PalabrasClaves ; }
        }


        #endregion
        #region Eventos del form

        #region Pagina

        protected void Page_Load(object sender, EventArgs e)
        {
            Inicializacion();
            if (!IsPostBack)
            {
                LoadSecurity(HttpContext.Current.User.Identity.Name);
                PermitirAlta(btnAgregar);
                CargarFiltro();
                CargarLista();
            }
        }

        #endregion
        #region Botones

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            GuardarFiltro();
            grdListado.PageIndex = 0;
            CargarLista();
        }

        void btnAgregar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                AbrirPantallaABM();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion
        #region Grilla

        void grdListado_Editing(object sender, GridViewEditEventArgs e)
        {
            int indice = grdListado.PageSize * grdListado.PageIndex + e.NewEditIndex;
            int id = Convert.ToInt32(dtListado.Rows[indice][0]);
            AbrirPantallaABM(id);
        }

        void grdListado_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int indice = grdListado.PageSize * grdListado.PageIndex + e.RowIndex;
            int id = Convert.ToInt32(dtListado.Rows[indice][0]);
            try
            {
                Eliminar(id);
                CargarLista();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Baja, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void grdListado_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdListado.PageIndex = e.NewPageIndex;
            CargarLista();
        }

        void grdListado_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                #region Inicializacion Fila

                //Botón eliminar
                ImageButton btnEliminar = e.Row.FindControl("btnEliminar") as ImageButton;
                if (btnEliminar != null)
                    btnEliminar.OnClientClick = String.Format("return confirm('{0}')", WebConfigEntity.GetValueByKay(KEYs.MENSAJE_ELIMINAR_ELEMENTO));

                #endregion
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        #endregion



        #endregion
        #region Inicialización


        void Inicializacion()
        {
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            btnAgregar.Click += new ImageClickEventHandler(btnAgregar_Click);
            grdListado.RowEditing += new GridViewEditEventHandler(grdListado_Editing);
            grdListado.RowDeleting += new GridViewDeleteEventHandler(grdListado_RowDeleting);
            grdListado.PageIndexChanging += new GridViewPageEventHandler(grdListado_PageIndexChanging);
            grdListado.RowDataBound += new GridViewRowEventHandler(grdListado_RowDataBound);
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
                //grdListado.DataSource = (new PalabraClaveManager()).GetDataSet();
                //DataTable dt = ((DataSet)grdListado.DataSource).Tables[0];
                //grdListado.DataBind();

                PalabraClaveManager manejador = new PalabraClaveManager();
                grdListado.DataSource = manejador.GetDataTable(txtDescripcion.Text);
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
        #region Eliminación


        void Eliminar(int id)
        {
            //RegionManejador manejador = new RegionManejador();
            PalabraClaveManager manejador = new PalabraClaveManager();
            //manejador.Eliminar(id);
            manejador.Delete(id); // Solo se elimina de la tabla de Palabras Clave en Lumini, no así de la lista homonima en Sharepoint (http://www.iae.edu.ar/pi)
        }

        #endregion

        #region Pantalla ABM


        void AbrirPantallaABM()
        {
            AbrirPantallaABM(0);
        }

        void AbrirPantallaABM(int id)
        {
            //string pagina = "RegionesEditar.aspx";
            string pagina = "PalabrasClavesEditar.aspx";
            if (id != 0)
                pagina += "?ID=" + id.ToString();
            Response.Redirect(pagina);
        }


        #endregion
    }
}
