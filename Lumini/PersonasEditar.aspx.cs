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
    public partial class PersonasEditar : PersonaController
    {

        #region Propiedades


        Persona PersonaOwner
        {
            get { return (Persona)Session["persona"]; }
            set { Session.Add("persona", value); }
        }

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
            get { return Modulos.Personas; }
        }


        #endregion
        #region Eventos del Form


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Inicializacion();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void btnCancelar_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                VolverAListado();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbGrabar_Click(object sender, ImageClickEventArgs e)
        {
            try{
                Grabar();
                if (Request.QueryString["r"] != null)
                    VolverAListado();
                else
                    Response.Redirect("PersonasEditar.aspx?ocultarHeader=1");
                
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void chkAcademico_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SetearProcedencia(chkAcademico, txtProcedencia);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void ddlSexo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                CalcularCUIL(txtDocumento, ddlSexo, ddlPais, txtCuil);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void ddlPais_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
            CalcularCUIL(txtDocumento, ddlSexo, ddlPais, txtCuil);
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), esNuevo ? Procesos.Alta : Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void txtDocumento_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalcularCUIL(txtDocumento, ddlSexo, ddlPais, txtCuil);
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
            IniEventos();
            if (!IsPostBack)
            {
                IniCombos();
                IniTextBoxes();
                IniCheckBoxes();
                IniFechas();
            }
            IniValidaciones();
            if(Request.QueryString["r"]!=null)
                btnCancelar.Visible = true;
        }

        void IniPropiedades()
        {
            ID = 0;
            //if (Request.QueryString[EnumQueryStringPatameters.id.ToString()] != null && Request.QueryString[EnumQueryStringPatameters.id.ToString()] != string.Empty)
            //    ID = Convert.ToInt32(Request.QueryString[EnumQueryStringPatameters.id.ToString()]);
            //Entidad
            PersonaOwner = esNuevo ? new Persona() : (new PersonaManager()).Get(ID);
        }

        void IniEventos() {
            btnCancelar.Click += new ImageClickEventHandler(btnCancelar_Click);
            imbGrabar.Click += new ImageClickEventHandler(imbGrabar_Click);
            chkAcademico.CheckedChanged += new EventHandler(chkAcademico_CheckedChanged);
            ddlSexo.SelectedIndexChanged += new EventHandler(ddlSexo_SelectedIndexChanged);
            ddlPais.SelectedIndexChanged += new EventHandler(ddlPais_SelectedIndexChanged);
            txtDocumento.TextChanged += new EventHandler(txtDocumento_TextChanged);
        }

        void IniCombos() {
            LlenarComboSexo(PersonaOwner.Sexo != 0 ? PersonaOwner.Sexo.ToString() : ControlManager.ComboValorExtra.ToString());
            LlenarComboPais(PersonaOwner.IdPais.ToString());
            LlenarComboTipoDocumento(PersonaOwner.idTipoDocumento.ToString());
            LlenarComboDear(PersonaOwner.Id_Dear.ToString());
        }

        void IniTextBoxes() {
            txtNombre.Text = PersonaOwner.PrimerNombre;
            txtSegundoNombre.Text = PersonaOwner.SegundoNombre;
            txtApellido.Text = PersonaOwner.Apellidos;
            txtDocumento.Text = PersonaOwner.Documento;
            txtCuil.Text = PersonaOwner.CUIL;
            txtProcedencia.Value = PersonaOwner.Procedencia;
            txtUsuarioNT.Text = PersonaOwner.UsuarioNT;
            txtEmail.Text = PersonaOwner.Email;
        }

        void IniCheckBoxes() {
            chkAcademico.Checked = PersonaOwner.Academico;
        }

        void IniFechas() {
            rdpFechaNacimiento.SelectedDate = PersonaOwner.FechaNacimiento;
        }

        void IniValidaciones()
        {
            SetearProcedencia(chkAcademico, txtProcedencia);
        }


        #endregion
        #region Componentes Web

        void LlenarComboSexo(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlSexo, WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_MASCULINO) + "," + WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_FEMENINO), "Masculino,Femenino", ControlManager.ComboElementoExtra.Vacio, valorInicial);
        }

        void LlenarComboPais(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlPais, (new PaisManejador()).GetList(), "Id", "Descripcion", ControlManager.ComboElementoExtra.Vacio, valorInicial);
        }

        void LlenarComboTipoDocumento(string valorInicial)
        {
            ControlManager.LlenarCombo(ddlTipoDocumento, (new TipoDocumentoManager()).GetList(), "Id", "Nombre", ControlManager.ComboElementoExtra.Vacio, valorInicial);
        }

        void LlenarComboDear(string ValorInicial)
        {
            ControlManager.LlenarCombo(ddlDear, (new DearManager()).GetList(), "Id", "DescripcionEspanol", ControlManager.ComboElementoExtra.Vacio);
        }


        #endregion Componentes Web
        #region Otras Funciones

        void VolverAListado()
        {
            Response.Redirect("Personas.aspx");
        }

        void Grabar()
        {
            Save(PersonaOwner, txtCuil.Text, txtNombre.Text, txtSegundoNombre.Text, txtApellido.Text, ddlTipoDocumento.SelectedValue, txtDocumento.Text, txtProcedencia.Value, txtEmail.Text, txtUsuarioNT.Text, chkAcademico.Checked, rdpFechaNacimiento.SelectedDate, ddlSexo.SelectedValue, ddlPais.SelectedValue, ddlDear.SelectedValue);
        }


        #endregion

    }
}
