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
    public partial class RegionesEditar : PaginaAbstracta
    {

        #region Constantes


        private const string TITULO_DOCUMENTO = "Regiones - Edición";
        private const string TITULO_PAGINA = "Región";
        private const string PAGINA_LISTADO = "Regiones.aspx";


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

        string TituloDocumento
        {
            get { return TITULO_DOCUMENTO; }
        }

        string TituloPagina
        {
            get { return TITULO_PAGINA; }
        }

        Modulos Modulo
        {
            get { return Modulos.Regiones; }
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
            catch (Exception ex){
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo?Procesos.Alta:Procesos.Modificacion, Modulo);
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
            this.Title = TituloDocumento;
            spaTitulo.InnerHtml = TituloPagina;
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
            rfvDescripcion.ErrorMessage = RegionManejador.DESC_VALID_OBLIGATORIO;
        }


        #endregion


        #region Carga


        void Cargar()
        {
            RegionManejador manejador = new RegionManejador();
            Region entidad = manejador.Get(ID);
            txtDescripcion.Text = entidad.Descripcion;
            ts = entidad.Ts;
        }


        #endregion


        #region Pantalla listado

        void VolverAListado()
        {
            Response.Redirect(PAGINA_LISTADO);
        }

        #endregion


        #region Persistencia


        void Grabar()
        {
            Region entidad = new Region();
            entidad.Id = ID;
            entidad.Ts = ts;
            entidad.Descripcion = txtDescripcion.Text;

            RegionManejador manejador = new RegionManejador();
            manejador.Grabar(entidad);
            VolverAListado();
        }


        #endregion

    }
}
