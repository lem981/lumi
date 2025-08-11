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
    public partial class UsuariosEditar : PersonaController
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
                //MostrarAlerta("La persona se ha dado de alta exitosamente.");
                Response.Redirect("PersonasEditar.aspx?ocultarHeader=1");
                //VolverAListado();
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
                IniTextBoxes();
            }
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
        }

        void IniTextBoxes() {
            txtNombre.Text = PersonaOwner.PrimerNombre;
            txtApellido.Text = PersonaOwner.Apellidos;
            txtUsuario.Text = PersonaOwner.UsuarioNT;
            txtEmail.Text = PersonaOwner.Email;
        }


        #endregion
        #region Componentes Web


        #endregion Componentes Web
        #region Otras Funciones

        void VolverAListado()
        {
            Response.Redirect("Usuarios.aspx");
        }

        void Grabar()
        {
            //Save(PersonaOwner, txtCuil.Text, txtNombre.Text, txtApellido.Text, txtProcedencia.Value, txtEmail.Text, txtUsuarioNT.Text, chkAcademico.Checked);
        }


        #endregion

    }
}
