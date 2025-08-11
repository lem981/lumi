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
using Lumini.PageControllers;

namespace Lumini
{
    public partial class PedidosPublishing : PedidosPublishingController
    {

        #region Constantes

        private const bool CARGAR_LISTA_AL_INICIO = false;
        private const int COLUMNA_ID = 8;
        private const int COLUMNA_FACTURAR = 2;
        private const int COLUMNA_FACTURADO = 10;


        #endregion
        #region Propiedades


        bool CargarListaAlInicio
        {
            get { return CARGAR_LISTA_AL_INICIO; }
        }

        Modulos Modulo
        {
            get { return Modulos.PedidosPublishing; }
        }

        List<UsuarioIAEPublishing> UsuariosPublishing
        {
            get { return (List<UsuarioIAEPublishing>)Session["listaUsuariosPublishing"]; }
            set { Session.Add("listaUsuariosPublishing", value); }
        }
        DateTime FechaDesde
        {
            
            get { return (DateTime)Session["fechaDesde"]; }
            set { Session.Add("fechaDesde", value); }
        }
        DateTime FechaHasta
        {
            get { return (DateTime)Session["fechaHasta"]; }
            set { Session.Add("fechaHasta", value); }
        }
        int Estado
        {
            get { return (int)Session["idEstado"]; }
            set { Session.Add("idEstado", value); }
        }

        bool Facturado
        {
            get { return (bool)Session["facturado"]; }
            set { Session.Add("facturado", value); }
        }

        int UsuarioPublishing
        {
            get { return (int)Session["idUsuarioPublishing"]; }
            set { Session.Add("idUsuarioPublishing", value); }
        }
        string UsuarioNombre
        {
            get { return (string)Session["UsuarioNombre"]; }
            set { Session.Add("UsuarioNombre", value); }
        }

        int TipoUsuario
        {
            get { return (int)Session["idTipoUsuario"]; }
            set { Session.Add("idTipoUsuario", value); }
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
                if (CargarListaAlInicio) CargarLista();
                if (Session["facturado"] != null)
                {
                  
                    int TipoFactura = Convert.ToInt32(Facturado);
                    ddlFacturacion.SelectedIndex =TipoFactura;
                    if (Session["fechaDesde"] != null)
                    {
                        rdpFechaDesde.SelectedDate = FechaDesde;
                    }
                    if (Session["fechaHasta"] != null)
                    {
                        rdpFechaHasta.SelectedDate = FechaHasta;
                    }
                    ddlEstado.SelectedIndex = Estado;
                    ddlTipoUsuario.SelectedIndex = TipoUsuario;
                    txtBuscadorPersona.Value = UsuarioNombre;
                }
                 btnFiltrar_Click(null,null);
            

                }

        }

        #endregion
        #region Botones

        void btnFiltrar_Click(object sender, ImageClickEventArgs e)
        {
            grdListado.PageIndex = 0;
            CargarLista();
        }

        void btnLimpiar_Click(object sender, ImageClickEventArgs e)
        {
            grdListado.PageIndex = 0;
            LimpiarFiltro();
            LimpiarListado();
        }

        void btnFacturar_Click(object sender, EventArgs e)
        {
            FacturarLista();
            CargarLista();
            InicializarFacturar();
        }

        #endregion
        #region Grilla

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

        void grdListado_DataBound(object sender, EventArgs e)
        {
            MostrarOpcionFacturar(grdListado.Rows.Count > 0);
        }

        #endregion



        #endregion
        #region Inicialización


        void Inicializacion()
        {
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            btnLimpiar.Click += new ImageClickEventHandler(btnLimpiar_Click);
            btnFacturar.Click += new EventHandler(btnFacturar_Click);
            grdListado.PageIndexChanging += new GridViewPageEventHandler(grdListado_PageIndexChanging);
            grdListado.RowDataBound += new GridViewRowEventHandler(grdListado_RowDataBound);
            grdListado.RowUpdating+=new GridViewUpdateEventHandler(grdListado_RowUpdating);
            grdListado.RowDeleting+=new GridViewDeleteEventHandler(grdListado_RowDeleting);
            grdListado.DataBound += new EventHandler(grdListado_DataBound);

            if (!IsPostBack)
            {
                //UsuariosPublishing (todas)
                UsuariosPublishing = (new UsuarioIAEPublishingManager()).GetList();
                ControlManager.LlenarCombo(ddlEstado, (new EstadoPedidoManager()).GetList(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Todos, ControlManager.ComboValorExtra);
                ControlManager.LlenarCombo(ddlTipoUsuario, (new TipoUsuarioManager()).GetList(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Todos, ControlManager.ComboValorExtra);
                ControlManager.LlenarCombo(ddlFacturacion, "1", "Facturados", ControlManager.ComboElementoExtra.Todos, ControlManager.ComboValorExtra);
            }

            LlenarTextboxUsuario();
        }

        void LlenarTextboxUsuario()
        {
            try
            {
                StringBuilder srt = new StringBuilder();
                srt.Append("$(function() {var availableTags = [");
                srt.Append(StringDesdeLista(ListaStringDesdeLista(UsuariosPublishing)));
                srt.Append("];$(\"#" + txtBuscadorPersona.ClientID + "\").autocomplete({max: 10,source: availableTags});});");
                ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), srt.ToString(), true);
            }
            catch (Exception)
            {

                throw;
            }
        }

        //Habría que agregarle un parametro (separador) y utilizarla como una funcion generica
        protected List<string> ListaStringDesdeLista(IList<UsuarioIAEPublishing> listaUsuariosPublishing)
        {
            try
            {
                List<string> response = new List<string>();

                foreach (UsuarioIAEPublishing usuario in listaUsuariosPublishing)
                {
                    if (usuario.UsuarioSegundoNombre != null && usuario.UsuarioSegundoNombre != string.Empty)
                        response.Add(usuario.UsuarioApellido + ", " + usuario.UsuarioNombre + " " + usuario.UsuarioSegundoNombre);
                    else
                        response.Add(usuario.UsuarioApellido + ", " + usuario.UsuarioNombre);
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

        void LimpiarFiltro() {
            rdpFechaDesde.SelectedDate = null;
            rdpFechaHasta.SelectedDate = null;
            Session["fechaDesde"] = null;           
            Session["fechaHasta"] = null;
                                     
            ddlEstado.SelectedValue = ControlManager.ComboValorExtra;
            ddlFacturacion.SelectedValue = ControlManager.ComboValorExtra;
            ddlTipoUsuario.SelectedValue = ControlManager.ComboValorExtra;
            txtBuscadorPersona.Value = string.Empty;
        }

        void LimpiarListado() {
            grdListado.DataSource = null;
            grdListado.DataBind();
        }

        void InicializarFacturar() {
            txtNumeroFactura.Text = string.Empty;
        }

        #endregion
        #region Carga de datos

        void CargarLista()
        {
            try
            {
                DateTime fechaDesde = new DateTime(1900, 1, 1);
                if (rdpFechaDesde.SelectedDate != null)
                    fechaDesde = (DateTime)rdpFechaDesde.SelectedDate;
                DateTime fechaHasta = new DateTime(3000, 12, 31);
                if (rdpFechaHasta.SelectedDate != null)
                    fechaHasta = (DateTime)rdpFechaHasta.SelectedDate;
                fechaHasta = fechaHasta.AddHours(23);
                fechaHasta = fechaHasta.AddMinutes(59);
                fechaHasta = fechaHasta.AddSeconds(59);
                int idEstado = Convert.ToInt32(ddlEstado.SelectedValue);
                bool facturado = Convert.ToBoolean(Convert.ToInt32(ddlFacturacion.SelectedValue));
                int idUsuarioPublishing = 0;
                UsuarioIAEPublishing usuario = (new UsuarioIAEPublishingManager()).GetSearchAutoCompletar(UsuariosPublishing, txtBuscadorPersona.Value);
                if (usuario != null)
                    idUsuarioPublishing = usuario.Id;
                    UsuarioNombre = txtBuscadorPersona.Value;
                int idTipoUsuario = Convert.ToInt32(ddlTipoUsuario.SelectedValue);

                PedidoIAEPublishingManager manager = new PedidoIAEPublishingManager();
                grdListado.DataSource = manager.GetDataSource(fechaDesde, fechaHasta, idEstado, facturado, idUsuarioPublishing, idTipoUsuario);
                grdListado.DataBind();
                txtNumeroFactura.Text = string.Empty;


                if (rdpFechaDesde.SelectedDate != null)
                {
                    FechaDesde = fechaDesde;
                }
         
                if (rdpFechaHasta.SelectedDate != null)
                {
                    FechaHasta = fechaHasta;
                }

                TipoUsuario = idTipoUsuario;
                Estado = idEstado;
                Facturado = facturado;
                UsuarioPublishing = idUsuarioPublishing;


            
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void MostrarOpcionFacturar(bool mostrar)
        {
            string display = mostrar ? "block" : "none";
            string script = string.Format(trFacturar.ClientID + ".style.display='{0}';", display);
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), script, true);
        }

        #endregion
        #region Otras funciones


        void Eliminar(int id)
        {
            PedidoIAEPublishingManager manejador = new PedidoIAEPublishingManager();
            manejador.Delete(id);
        }

        void AbrirPantallaABM()
        {
            AbrirPantallaABM(0);
        }

        void AbrirPantallaABM(int id)
        {
 
            
            string pagina = "PedidosPublishingEditar.aspx";
            if (id != 0)
                pagina += "?ID=" + id.ToString();
            Response.Redirect(pagina);
            
        }

        void FacturarLista() {
            int? idPedido;
            bool? facturado;
            bool? facturar;
            HiddenField hdn;
            CheckBox chk;
            string nroFactura = txtNumeroFactura.Text;
            foreach (GridViewRow fila in grdListado.Rows)
            {
                idPedido = null;
                facturado = null;
                facturar = null;
                hdn = fila.FindControl("hfIf") as HiddenField;
                if (hdn != null)
                    idPedido = Convert.ToInt32(hdn.Value);
                hdn = fila.FindControl("hdnFacturado") as HiddenField;
                if (hdn != null)
                    facturado = Convert.ToBoolean(hdn.Value);
                chk = fila.FindControl("chkFacturar") as CheckBox;
                if (chk != null)
                    facturar = chk.Checked;

                if (idPedido != null && facturado != null && facturar != null && facturar == true)
                    Facturar((int)idPedido, nroFactura, (bool)facturado);
            }
        }


        #endregion

    }
}
