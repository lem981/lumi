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
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.PageControllers;

namespace Lumini
{
    public partial class TiposCambio : OrigenController
    {

        #region Constantes

        private const bool CARGAR_LISTA_AL_INICIO = true;

        #endregion


        #region Propiedades


        bool CargarListaAlInicio
        {
            get { return CARGAR_LISTA_AL_INICIO; }
        }

        Modulos Modulo
        {
            get { return Modulos.Origenes; }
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
                if (CargarListaAlInicio) CargarLista();
            }
        }

        #endregion


        #region Botones

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            grdListado.PageIndex = 0;
            CargarLista();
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
        /*
        void grdListado_Editing(object sender, GridViewEditEventArgs e)
        {
            //int indice = grdListado.PageSize * grdListado.PageIndex + e.NewEditIndex;
            //int id = Convert.ToInt32(dtListado.Rows[indice][0]);
            HiddenField _id = grdListado.Rows[e.RowIndex].FindControl("hfIf") as HiddenField;

            int id = 0;
            if (_id.Value != null)
                id = Convert.ToInt32(_id.Value);
                
            AbrirPantallaABM(id);
        }

        void grdListado_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int indice = grdListado.PageSize * grdListado.PageIndex + e.RowIndex;
            //int id = Convert.ToInt32(dtListado.Rows[indice][0]);
            int id = 0;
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
        */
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

        void grdListado_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            HiddenField _id = grdListado.Rows[e.RowIndex].FindControl("hfIf") as HiddenField;

            int id = 0;
            if (_id.Value != null)
                id = Convert.ToInt32(_id.Value);

            AbrirPantallaABM(id);
        }


        void grdListado_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            HiddenField _id = grdListado.Rows[e.RowIndex].FindControl("hfIf") as HiddenField;
            try
            {
                int id = 0;
                if (_id.Value != null)
                    id = Convert.ToInt32(_id.Value);
                Eliminar(id);
                CargarLista();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Baja, Modulo);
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
            //grdListado.RowEditing += new GridViewEditEventHandler(grdListado_Editing);
            //grdListado.RowDeleting += new GridViewDeleteEventHandler(grdListado_RowDeleting);
            grdListado.PageIndexChanging += new GridViewPageEventHandler(grdListado_PageIndexChanging);
            grdListado.RowDataBound += new GridViewRowEventHandler(grdListado_RowDataBound);

            grdListado.RowUpdating+=new GridViewUpdateEventHandler(grdListado_RowUpdating);
            grdListado.RowDeleting+=new GridViewDeleteEventHandler(grdListado_RowDeleting);
        }


        #endregion



        #region Carga de datos

        void CargarLista()
        {
            DateTime fechaMinima = new DateTime();
            DateTime fechaMaxima = new DateTime();
            if (rdpFecha.SelectedDate != null)
            {
                fechaMinima = new DateTime(rdpFecha.SelectedDate.Value.Year, rdpFecha.SelectedDate.Value.Month, 1);
                fechaMaxima = new DateTime(rdpFecha.SelectedDate.Value.Year, rdpFecha.SelectedDate.Value.Month, DateTime.DaysInMonth(rdpFecha.SelectedDate.Value.Year, rdpFecha.SelectedDate.Value.Month));
            }


            try
            {
                var _result = from A in (new TipoCambioManager()).GetList()
                              where
                                (rdpFecha.SelectedDate == null || ((Convert.ToDateTime(A.Fecha).CompareTo(fechaMinima) == 1 || Convert.ToDateTime(A.Fecha).CompareTo(fechaMinima) == 0) && (Convert.ToDateTime(A.Fecha).CompareTo(fechaMaxima) == -1 || Convert.ToDateTime(A.Fecha).CompareTo(fechaMaxima) == 0)))
                select new{
                    Id = A.Id,
                    Fecha = A.Fecha.ToString("dd/MM/yyyy"),
                    Paridad = A.Paridad
                };

                grdListado.DataSource = _result.ToList();
                //dtListado = (DataTable)grdListado.DataSource;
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
            TipoCambioManager manejador = new TipoCambioManager();
            manejador.Delete(id);
        }


        #endregion


        #region Pantalla ABM


        void AbrirPantallaABM()
        {
            AbrirPantallaABM(0);
        }

        void AbrirPantallaABM(int id)
        {
            string pagina = "TiposCambioEditar.aspx";
            if (id != 0)
                pagina += "?ID=" + id.ToString();
            Response.Redirect(pagina);
        }


        #endregion

    }
}
