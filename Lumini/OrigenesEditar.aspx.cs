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
    public partial class OrigenesEditar : PaginaAbstracta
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
            get { return Modulos.Origenes; }
        }


        #endregion


        #region Eventos del Form


        protected void Page_Load(object sender, EventArgs e)
        {
            Inicializacion();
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

        void IniValidaciones()
        {
            rfvDescripcion.ErrorMessage = OrigenManejador.DESC_VALID_OBLIGATORIO;
            rfvDescripcionCorta.ErrorMessage = OrigenManejador.DESC_CORTA_VALID_OBLIGATORIO;
        }


        #endregion

        #region Seguridad


        void EstablecerSeguridad() {
            //Se carga el menú y se valida el acceso al formulario
            LoadSecurity(HttpContext.Current.User.Identity.Name);
        }

        #endregion Seguridad


        #region Carga


        void Cargar()
        {
            OrigenManejador manejador = new OrigenManejador();
            Origen entidad = manejador.Get(ID);
            txtDescripcion.Text = entidad.Descripcion;
            txtDescripcionCorta.Text = entidad.DescripcionCorta;
            chkTieneConvenio.Checked = entidad.TieneConvenio;
            ts = entidad.Ts;
        }


        #endregion


        #region Pantalla listado

        void VolverAListado()
        {
            Response.Redirect("Origenes.aspx");
        }

        #endregion


        #region Persistencia


        void Grabar()
        {
            Origen entidad = new Origen();
            entidad.Id = ID;
            entidad.Ts = ts;
            entidad.Descripcion = txtDescripcion.Text;
            entidad.DescripcionCorta = txtDescripcionCorta.Text;
            entidad.TieneConvenio = chkTieneConvenio.Checked;

            OrigenManejador manejador = new OrigenManejador();
            manejador.Grabar(entidad);
            VolverAListado();
        }


        #endregion

    }
}
