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
    public partial class TiposMaterialEditar : TipoMaterialController
    {

        #region Propiedades


        TipoMaterial TipoMaterialOwner
        {
            get { return (TipoMaterial)Session["tipoMaterial"]; }
            set { Session.Add("tipoMaterial", value); }
        }

        int ID
        {
            get { return (int)ViewState["ID"]; }
            set { ViewState["ID"] = value; }
        }

        Modulos Modulo
        {
            get { return Modulos.TiposMaterialEditar; }
        }



        #endregion
        #region Eventos del Form


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                IniPropiedades();
                IniEventos();
                if (!IsPostBack)
                {
                    IniCombos();
                    MapearObjetoAForm();
                }
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Modificacion, Modulo);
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
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }

        void imbGrabar_Click(object sender, ImageClickEventArgs e)
        {
            try{
                MapearFormAObjeto();
                Grabar();
                VolverAListado();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Modificacion, Modulo);
                MostrarAlerta(ex.Message);
            }
        }


        #endregion
        #region Inicialización


        void IniPropiedades()
        {
            ID = 0;
            if (Request.QueryString[EnumQueryStringPatameters.id.ToString()] != null && Request.QueryString[EnumQueryStringPatameters.id.ToString()] != string.Empty)
                ID = Convert.ToInt32(Request.QueryString[EnumQueryStringPatameters.id.ToString()]);
            //Entidad
            TipoMaterialOwner = (new TipoMaterialManager()).Get(ID);
        }

        void IniEventos() {
            btnCancelar.Click += new ImageClickEventHandler(btnCancelar_Click);
            imbGrabar.Click += new ImageClickEventHandler(imbGrabar_Click);
        }

        void IniCombos() {
            LlenarComboCedeDerechos();
            LlenarComboPiePagina();
            LlenarComboISBN();
            LlenarComboMaterialProvisorio();
            LlenarComboDocumentoObligatorio();
            LlenarComboPublishing();
            LlenarComboSiplac();
            LlenarComboLumini();
        }


        #endregion
        #region Mapeos


        protected void MapearObjetoAForm()
        {
            txtDescripcion.Text = TipoMaterialOwner.Descripcion;
            txtDescripcionCorta.Text = TipoMaterialOwner.DescripcionCorta;
            txtDescripcionIngles.Text = TipoMaterialOwner.DescripcionIngles;
            ddlCedeDerechos.SelectedValue = TipoMaterialOwner.CedeDerechos.ToString();
            ddlPiePagina.SelectedValue = TipoMaterialOwner.PiePagina.ToString();
            ddlISBN.SelectedValue = TipoMaterialOwner.ISBN.ToString();
            ddlMaterialProvisorio.SelectedValue = Convert.ToInt32(TipoMaterialOwner.MaterialProvisorio).ToString();
            ddlDocumentoObligatorio.SelectedValue = Convert.ToInt32(TipoMaterialOwner.DocOblig).ToString();
            ddlPublishing.SelectedValue = Convert.ToInt32(TipoMaterialOwner.Publishing).ToString();
            ddlSIPLAC.SelectedValue = Convert.ToInt32(TipoMaterialOwner.SIPLAC).ToString();
            ddlLumini.SelectedValue = Convert.ToInt32(TipoMaterialOwner.Lumini).ToString();
        }

        protected void MapearFormAObjeto()
        {
            TipoMaterialOwner.Descripcion = txtDescripcion.Text;
            TipoMaterialOwner.DescripcionCorta = txtDescripcionCorta.Text;
            TipoMaterialOwner.DescripcionIngles = txtDescripcionIngles.Text;
            TipoMaterialOwner.CedeDerechos = Convert.ToInt32(ddlCedeDerechos.SelectedValue);
            TipoMaterialOwner.PiePagina = Convert.ToInt32(ddlPiePagina.SelectedValue);
            TipoMaterialOwner.ISBN = Convert.ToInt32(ddlISBN.SelectedValue);
            TipoMaterialOwner.MaterialProvisorio = Convert.ToBoolean(Convert.ToInt32(ddlMaterialProvisorio.SelectedValue));
            TipoMaterialOwner.DocOblig = Convert.ToBoolean(Convert.ToInt32(ddlDocumentoObligatorio.SelectedValue));
            TipoMaterialOwner.Publishing = Convert.ToBoolean(Convert.ToInt32(ddlPublishing.SelectedValue));
            TipoMaterialOwner.SIPLAC = Convert.ToBoolean(Convert.ToInt32(ddlSIPLAC.SelectedValue));
            TipoMaterialOwner.Lumini = Convert.ToBoolean(Convert.ToInt32(ddlLumini.SelectedValue));
        }

        #endregion Mapeos
        #region Componentes Web

        void LlenarComboCedeDerechos()
        {
            ddlCedeDerechos.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlCedeDerechos.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
            ddlCedeDerechos.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No_Obligatorio.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No_Obligatorio).ToString())));
        }

        void LlenarComboPiePagina()
        {
            ddlPiePagina.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlPiePagina.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
            ddlPiePagina.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No_Obligatorio.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No_Obligatorio).ToString())));
        }

        void LlenarComboISBN()
        {
            ddlISBN.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlISBN.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
            ddlISBN.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No_Obligatorio.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No_Obligatorio).ToString())));
        }

        void LlenarComboMaterialProvisorio()
        {
            ddlMaterialProvisorio.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlMaterialProvisorio.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
        }

        void LlenarComboDocumentoObligatorio()
        {
            ddlDocumentoObligatorio.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlDocumentoObligatorio.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
        }

        void LlenarComboPublishing()
        {
            ddlPublishing.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlPublishing.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
        }

        void LlenarComboSiplac()
        {
            ddlSIPLAC.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlSIPLAC.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
        }

        void LlenarComboLumini()
        {
            ddlLumini.Items.Add((new ListItem(EmunAmbitosTipoMaterial.No.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString())));
            ddlLumini.Items.Add((new ListItem(EmunAmbitosTipoMaterial.Si.ToString(), Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString())));
            chkExcluirNovedad.Checked = TipoMaterialOwner.ExcluyeNovedad;
        }

        #endregion Componentes Web
        #region Otras Funciones

        void VolverAListado()
        {
            Response.Redirect("TiposMaterial.aspx");
        }

        void Grabar()
        {
            TipoMaterialOwner.ExcluyeNovedad = chkExcluirNovedad.Checked;
            Save(TipoMaterialOwner);
        }


        #endregion

    }
}
