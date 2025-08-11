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

namespace Lumini
{
    public partial class PaisesEditar : PaginaAbstracta
    {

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
            get { return Modulos.Paises; }
        }


        #endregion


        #region Eventos del Form


        protected void Page_Load(object sender, EventArgs e)
        {
            Inicializacion();
            LoadSecurity(HttpContext.Current.User.Identity.Name);
            if (!IsPostBack)
            {
                if (!esNuevo)
                    Cargar();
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
            IniBotones();
            IniCombos();
            IniValidaciones();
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
        }

        void IniCombos() {
            if (!IsPostBack){
                LlenarComboRegion(ControlManager.ComboValorExtra.ToString());
            }
        }

        void IniValidaciones()
        {
            rfvDescripcion.ErrorMessage = PaisManejador.DESC_VALID_OBLIGATORIO;
            cvRegion.ErrorMessage = PaisManejador.REGION_VALID_OBLIGATORIO;
            //rfvRegion.ErrorMessage = PaisManejador.REGION_VALID_OBLIGATORIO;
        }


        #endregion


        #region Carga


        void Cargar()
        {
            Pais entidad = (new PaisManejador()).Get(ID);
            txtDescripcion.Text = entidad.Descripcion;
            ddlRegion.SelectedValue = entidad.IdRegion.ToString();
            ts = entidad.Ts;
        }


        #endregion


        #region Otras funciones

        void LlenarComboRegion(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlRegion, (new RegionManejador()).GetList(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Seleccione, valorInicial);
        }

        void VolverAListado()
        {
            Response.Redirect("Paises.aspx");
        }


        void Grabar()
        {
            Pais entidad = new Pais();
            entidad.Id = ID;
            entidad.Ts = ts;
            entidad.Descripcion = txtDescripcion.Text;
            entidad.IdRegion = Convert.ToInt32(ddlRegion.SelectedValue);

            (new PaisManejador()).Grabar(entidad);
            VolverAListado();
        }


        #endregion

    }
}
