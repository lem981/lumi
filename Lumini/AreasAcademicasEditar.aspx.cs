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
    public partial class AreasAcademicasEditar : PaginaAbstracta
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

        bool esNuevo {
            get { return ID == 0; }
        }

        
        Modulos Modulo
        {
            get { return Modulos.AreasAcademicas; }
        }


        #endregion


        #region Eventos del Form


        protected void Page_Load(object sender, EventArgs e)
        {
            Inicializacion();
            if (!IsPostBack){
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

        void IniPropiedades() {
            ID = 0;
            if (Request.QueryString["ID"] != null && Request.QueryString["ID"] != string.Empty)
                ID = Convert.ToInt32(Request.QueryString["ID"]);
        }

        void IniBotones() {
            btnCancelar.Click += new ImageClickEventHandler(btnCancelar_Click);
            btnGrabar.Click += new ImageClickEventHandler(btnGrabar_Click);
        }

        void IniValidaciones() {
            rfvDescripcionCorta.ErrorMessage = AreaAcademicaManejador.DESC_CORTA_VALID_OBLIGATORIO;
            rfvDescripcionInterna.ErrorMessage = AreaAcademicaManejador.DESC_INTERNA_VALID_OBLIGATORIO;
            rfvDescripcionExterna.ErrorMessage = AreaAcademicaManejador.DESC_EXTERNA_VALID_OBLIGATORIO;
        }


        #endregion


        #region Carga


        void Cargar(){
            AreaAcademicaManejador manejador = new AreaAcademicaManejador();
            AreaAcademica entidad = manejador.Get(ID);
            txtDescripcionCorta.Text = entidad.DescripcionCorta;
            txtDescripcionExterna.Text = entidad.DescripcionExterna;
            txtDescripcionInterna.Text = entidad.DescripcionInterna;
            txtDescripcionExtIngles.Text = entidad.DescripcionIngles;
            ts = entidad.Ts;
        }


        #endregion


        #region Pantalla listado

        void VolverAListado() {
            Response.Redirect("AreasAcademicas.aspx");
        }

        #endregion


        #region Persistencia


        void Grabar() {
            AreaAcademica entidad = new AreaAcademica();
            entidad.Id = ID;
            entidad.Ts = ts;
            entidad.DescripcionCorta = txtDescripcionCorta.Text;
            entidad.DescripcionExterna = txtDescripcionExterna.Text;
            entidad.DescripcionInterna = txtDescripcionInterna.Text;
            entidad.DescripcionIngles = txtDescripcionExtIngles.Text;

            AreaAcademicaManejador manejador = new AreaAcademicaManejador();
            manejador.Grabar(entidad);
            VolverAListado();
        }


        #endregion

    }
}
