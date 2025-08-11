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
using Lumini.BusinessLogic.Security;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;

namespace Lumini
{
    public partial class Personas : PageControllers.PersonaController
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
        
        string FiltroNombreApellido
        {
            get { return (string)Session["FiltroNombreApellidoPe"]; }
            set { Session["FiltroNombreApellidoPe"] = value; }
        }

        bool CargarListaAlInicio
        {
            get { return CARGAR_LISTA_AL_INICIO; }
        }

        Modulos Modulo
        {
            get { return Modulos.Personas; }
        }

        List<Persona> ListaPersonas
        {
            get { return (List<Persona>)Session["listaPersonas"]; }
            set { Session.Add("listaPersonas", value); }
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
                    PermitirAlta(btnAgregar);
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

        void grdListado_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "Sincronizar":
                        int indice = Convert.ToInt32(e.CommandArgument);
                        HiddenField hfIf = grdListado.Rows[indice].FindControl("hfIf") as HiddenField;
                        if (hfIf != null)
                        {
                            BPM.Manager.AltaPersona((new PersonaManager()).Get(Convert.ToInt32(hfIf.Value)), (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                        }
                        Persona _pEntity = (new PersonaManager()).Get((int.Parse(hfIf.Value.ToString())));
                        _pEntity.SincronismoOk = true;                        
                        (new PersonaManager()).Update(_pEntity);
                        CargarLista();                        
                        break;
                }
            }
            catch (Exception ex) {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta_Persona, Modulo);
                MostrarAlerta(ex.Message);
            }
            finally { }
        }

        #endregion

        #endregion
        #region Inicialización


        void Inicializacion()
        {
            btnFiltrar.Click += new ImageClickEventHandler(btnFiltrar_Click);
            btnAgregar.Click += new ImageClickEventHandler(btnAgregar_Click);
            grdListado.PageIndexChanging += new GridViewPageEventHandler(grdListado_PageIndexChanging);
            grdListado.RowCommand += new GridViewCommandEventHandler(grdListado_RowCommand);

            //Personas (todas)
            ListaPersonas = (new PersonaManager()).GetList();
            //cargo la lista de personas
            StringBuilder srt = new StringBuilder();
            srt.Append("$(function() {var availableTags = [");
            srt.Append(StringDesdeLista(ListaStringDesdeLista(ListaPersonas)));
            srt.Append("];$(\"#" + txtNombreApellido.ClientID + "\").autocomplete({max: 10,source: availableTags});});");
            ScriptManager.RegisterStartupScript(this, this.GetType(), new Guid().ToString(), srt.ToString(), true);

        }


        #endregion
        #region Filtro

        void CargarFiltro()
        {
            txtNombreApellido.Value = FiltroNombreApellido;
        }

        void GuardarFiltro()
        {
            FiltroNombreApellido = txtNombreApellido.Value;
        }

        #endregion
        #region Carga de datos

        void CargarLista()
        {
            try
            {
                grdListado.DataSource = (new PersonaManager()).GetDataSet(txtNombreApellido.Value).Tables[0];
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
            string pagina = "PersonasEditar.aspx?r=t";
            if (id != 0)
                pagina += String.Format("&{0}={1}", EnumQueryStringPatameters.id.ToString(), id.ToString());
            Response.Redirect(pagina);
        }


        //Habría que agregarle un parametro (separador) y utilizarla como una funcion generica
        protected List<string> ListaStringDesdeLista(IList<Persona> listaPersonas)
        {
            try
            {
                List<string> response = new List<string>();

                foreach (Persona persona in listaPersonas)
                {
                    if (persona.SegundoNombre != null && persona.SegundoNombre != string.Empty)
                        response.Add(persona.Apellidos + ", " + persona.PrimerNombre + " " + persona.SegundoNombre);
                    else
                        response.Add(persona.Apellidos + ", " + persona.PrimerNombre);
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

        #endregion Otras funciones

    }
}
