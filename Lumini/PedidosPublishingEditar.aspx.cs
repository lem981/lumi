using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.PageControllers;

namespace Lumini
{
    public partial class PedidosPublishingEditar : PedidosPublishingController
    {


        #region Constantes

        private const int COLUMNA_SUBTOTAL_USD = 6;
        private const int COLUMNA_SUBTOTAL_PESOS = 7;

        #endregion 


        #region Propiedades


        int ID
        {
            get { return (int)ViewState["ID"]; }
            set { ViewState["ID"] = value; }
        }

        byte[] ts
        {
            get { return (byte[])ViewState["ts"]; }
            set { ViewState["ts"] = value; }
        }

        bool esNuevo
        {
            get { return ID == 0; }
        }

        Modulos Modulo
        {
            get { return Modulos.PedidosPublishing; }
        }

        private decimal _totalUSD = 0;
        private decimal _totalPesos = 0;


        #endregion


        #region Eventos del Form


        protected void Page_Load(object sender, EventArgs e)
        {


            Inicializacion();
            if (!IsPostBack)
            {
                if (!esNuevo)
                    MapearEntidadAVista();
            }
        }

        void btnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            VolverAListado();
        }

        void btnGrabar_Click(object sender, ImageClickEventArgs e)
        {
            try{
                Grabar();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }


        #endregion


        #region Inicialización


        void Inicializacion()
        {
            IniPropiedades();
            IniCombos();
            IniBotones();
        }

        void IniPropiedades()
        {
            ID = 0;
            if (Request.QueryString["ID"] != null && Request.QueryString["ID"] != string.Empty)
                ID = Convert.ToInt32(Request.QueryString["ID"]);
        }

        void IniBotones()
        {
            btnCancelar.Click += new ImageClickEventHandler(btnCancelar_Click);
            btnGrabar.Click += new ImageClickEventHandler(btnGrabar_Click);
            grdMateriales.RowDataBound += new GridViewRowEventHandler(grdMateriales_RowDataBound);
        }

        void grdMateriales_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if( e.Row.RowType.ToString().Equals("DataRow")){
                    _totalUSD += Convert.ToDecimal(e.Row.Cells[COLUMNA_SUBTOTAL_USD].Text);
                    _totalPesos += Convert.ToDecimal(e.Row.Cells[COLUMNA_SUBTOTAL_PESOS].Text);

                    lblTotalUSD.Text = _totalUSD.ToString();
                    lblTotalPesos.Text = _totalPesos.ToString();
                }

            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void IniCombos() {
            if (!IsPostBack)
            {
                ControlManager.LlenarCombo(ddlEstado, (new EstadoPedidoManager()).GetList(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Seleccione, ControlManager.ComboValorExtra);
                ControlManager.LlenarCombo(ddlFacturado, "True,False", "Sí,No", ControlManager.ComboElementoExtra.Seleccione, ControlManager.ComboValorExtra);
            }
        }


        #endregion

        #region Seguridad


        void EstablecerSeguridad() {
            //Se carga el menú y se valida el acceso al formulario
            LoadSecurity(HttpContext.Current.User.Identity.Name);
        }

        #endregion Seguridad


        #region Otras funciones

        void MapearEntidadAVista() {

            PedidoIAEPublishingManager pedidoMan = new PedidoIAEPublishingManager();
            PedidoIAEPublishing pedido = pedidoMan.Get(ID);

            // Campos del comprador
            UsuarioIAEPublishing comprador = (new UsuarioIAEPublishingManager()).Get(pedido.IdUsuarioIAEP);
            if (comprador != null)
            {
                rdpFecha.SelectedDate = pedido.Fecha;
                txtNombre.Text = comprador.UsuarioNombre;
                txtSegundoNombre.Text = comprador.UsuarioSegundoNombre;
                txtApellido.Text = comprador.UsuarioApellido;
                txtTelefono.Text = comprador.UsuarioTelefono;
                txtEmail.Text = comprador.UsuarioEmail;
                txtCelular.Text = comprador.UsuarioCelular;
                TipoUsuario tipoUsuario = (new TipoUsuarioManager()).Get(comprador.IdTipoUsuario);
                if(tipoUsuario != null)
                    txtTipoUsuario.Text = tipoUsuario.Descripcion;
            }

            // Grilla de materiales
            grdMateriales.DataSource = pedidoMan.GetMateriales(ID);
            grdMateriales.DataBind();
            if (grdMateriales.Rows.Count > 0) {
                lblTotal.Visible = true;
                lblTotalUSD.Visible = true;
                lblTotalPesos.Visible = true;
                lblSignoUSD.Visible = true;
                lblSignoPesos.Visible = true;
            }

            // Campos de Decidir
            DecidirResultado decidir = (new DecidirResultadoManager()).GetNroOperacion(pedido.Id);
            if (decidir != null)
            {
                txtTarjeta.Text = decidir.Tarjeta;
                txtCodigoAutorizacion.Text = decidir.CodAutorizacion;
                txtTitular.Text = decidir.Titular;
                txtCuotas.Text = decidir.Cuotas.ToString();
                txtImporte.Text = decidir.Monto.ToString();
                txtResultado.Text = decidir.Resultado;
            }

            // Campos propios del pedido
            ddlEstado.SelectedValue = pedido.IdEstadoPedido.ToString();
            ddlFacturado.SelectedValue = pedido.Facturado.ToString();
            txtNumeroFactura.Text = pedido.NroFactura;
        }

        void VolverAListado()
        {
            Response.RedirectLocation = "PedidosPublishing.aspx";
            Response.Redirect("PedidosPublishing.aspx");
        }


        void Grabar()
        {
            PedidoIAEPublishingManager pedidoMan = new PedidoIAEPublishingManager();
            PedidoIAEPublishing pedido = pedidoMan.Get(ID);
            Save(pedido, ddlEstado.SelectedValue, ddlFacturado.SelectedValue, txtNumeroFactura.Text);
            //pedido.IdEstadoPedido = Convert.ToInt32(ddlEstado.SelectedValue);
            //pedido.Facturado = Convert.ToBoolean(ddlFacturado.SelectedValue);
            //pedido.NroFactura = txtNumeroFactura.Text;

            //pedidoMan.Update(pedido);
            VolverAListado();
        }


        #endregion


        

    }
}
